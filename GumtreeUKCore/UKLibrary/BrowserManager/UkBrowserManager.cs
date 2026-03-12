using EmbeddedBrowser;
using GumtreeDominatorCore;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Enums.EmbeddedBrowser;
using GumtreeDominatorCore.Interfaces;
using GumtreeDominatorCore.Models;
using GumtreeDominatorCore.Models.Ukmodel;
using GumtreeDominatorCore.Request;
using GumtreeDominatorCore.Utility;
using GumtreeUKCore.UkResponseHandler;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using static SQLite.SQLite3;

namespace GumtreeUKCore.UKLibrary.BrowserManager
{
    public interface IUkBrowserManager : IBrowserManager
    {
        BrowserWindow BrowserWindow { get; set; }
        CancellationToken CancellationToken { get; set; }
        IResponseParameter LoginResponse(GumtreeAccountModel account);
        void CloseBrowser(GumtreeAccountModel account);
        IResponseParameter GetPagination(string url);
        IResponseParameter Scrape(string url);
        AdPostResponseHandler PublishAdPost(CreateAdPostInfo createAdPostinfo, GumtreeAccountModel account);
    }
    public class UkBrowserManager : IUkBrowserManager
    {
        public BrowserWindow BrowserWindow { get; set; }
        public CancellationToken CancellationToken { get; set; }
        public KeyValuePair<int, int> ScreenResolution { get; set; } = Utilities.GetScreenResolution();
        public UkBrowserManager()
        {

        }
        public bool BrowserLogin(GumtreeAccountModel account, CancellationToken cancellationToken, LoginType loginType = LoginType.AutomationLogin)
        {

            Application.Current.Dispatcher.Invoke(async () =>
            {
                CancellationToken = cancellationToken;
                BrowserWindow = new BrowserWindow(account, isNeedResourceData: true)
                {
                    Visibility = Visibility.Visible
                };
                await BrowserWindow.SetCookie();
                BrowserWindow.Show();
                //                if (loginType == LoginType.BrowserLogin)
                //                    BrowserWindow.Visibility = Visibility.Visible;
                //                else
                //                    BrowserWindow.Visibility = Visibility.Hidden;
                //#if DEBUG
                //                BrowserWindow.Visibility = Visibility.Visible;
                //#endif
                BrowserWindow.Visibility = Visibility.Visible;
                await UkBrowserLogin(account);

            }).Wait();

            //var last3Min = DateTime.Now.AddMinutes(2);
            //while (!BrowserWindow._isLoggedIn && last3Min >= DateTime.Now)
            //{
            //    account.Token.ThrowIfCancellationRequested();
            //    if (last3Min.AddMinutes(3.5) < DateTime.Now && account.IsUserLoggedIn)
            //    {
            //        if (BrowserWindow.GumtreeAccountModel != null)
            //            // ReSharper disable once RedundantAssignment
            //            account = BrowserWindow.GumtreeAccountModel;
            //        break;
            //    }

            //    Thread.Sleep(2000);
            //}

            return account.IsUserLoggedIn;
        }

        public void CloseBrowser(GumtreeAccountModel account)
        {
            try
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    if (account.IsRunProcessThroughBrowser)
                        BrowserWindow.Close();
                });
            }
            catch (Exception ex)
            {
            }

            Thread.Sleep(1000);
        }

        public IResponseParameter LoginResponse(GumtreeAccountModel account)
        {
            return null;
        }
        private async Task UkBrowserLogin(GumtreeAccountModel account)
        {
            var last3Min1 = DateTime.Now.AddMinutes(3);
            while (!BrowserWindow._isLoggedIn)
            {
                if (!BrowserWindow.IsLoaded)
                {
                    await Task.Delay(2000, account.Token);
                    continue;
                }
                account.Token.ThrowIfCancellationRequested();

                var getPageText = await BrowserWindow.GetPageSourceAsync();
                if (getPageText.Contains("There was a problem logging in, try again later."))
                    return;

                if (getPageText.Contains("google-login-button") && !getPageText.Contains("Your username or password is incorrect"))
                {
                    BrowserWindow.BrowserAct(ActType.EnterValueById, "email", 1, 1,
                        account.AccountBaseModel.UserName);
                }

                if (getPageText.Contains("google-login-button") && !getPageText.Contains("Your username or password is incorrect"))
                {
                    BrowserWindow.BrowserAct(ActType.EnterValueById, "fld-password", 1, 1,
                        account.AccountBaseModel.Password);
                    BrowserWindow.BrowserAct(ActType.ClickByClass, "btn-primary btn-full-width", delayAfter: 1);
                }

                account.Token.ThrowIfCancellationRequested();

                if (last3Min1 < DateTime.Now)
                {
                    var item = await BrowserWindow.GetPaginationDataList("gumtree", true);
                    if (item.Count == 0)
                    {
                        account.AccountBaseModel.Status = AccountStatus.ProxyNotWorking;
                        account.IsUserLoggedIn = false;
                        break;
                    }
                    else
                    {
                        account.AccountBaseModel.Status = AccountStatus.InvalidCredentials;
                        account.IsUserLoggedIn = false;
                        break;
                    }
                }
                account.Token.ThrowIfCancellationRequested();
                if (!BrowserWindow._isLoggedIn)
                {
                    var result = await BrowserWindow.GetPageSourceAsync();
                    if (result.Contains("Your username or password is incorrect") || result.Contains(" Please enter a valid email address.") || result.Contains(" Too short. Please enter at least 6 characters."))
                    {
                        account.AccountBaseModel.Status = AccountStatus.InvalidCredentials;
                        account.IsUserLoggedIn = false;
                        break;
                    }
                    if (!string.IsNullOrEmpty(result) && result.Contains("userLoggedIn: true"))
                    {
                        account.IsUserLoggedIn = true;
                        BrowserWindow._isLoggedIn = true;
                        await BrowserWindow.SaveCookies();
                        BrowserWindow.LoadPostPage(account.IsUserLoggedIn);
                    }
                }
                account.Token.ThrowIfCancellationRequested();
                await Task.Delay(2000, account.Token);

                if (account.IsUserLoggedIn)
                    break;
            }
        }

        public IResponseParameter GetPagination(string url)
        {
            //for pagination and scraping browser visible is not required
            Application.Current.Dispatcher.Invoke(async () =>
            {
                BrowserWindow.Visibility = Visibility.Hidden;
#if DEBUG
                BrowserWindow.Visibility = Visibility.Visible;
#endif
                Task.Delay(2000);
            });
            var isRunning = true;
            int counter = 0;
            var response = new ResponseParameter();
            Application.Current.Dispatcher.Invoke(async () =>
            {
                try
                {
                    response.Response = await BrowserWindow.GoToCustomUrl(url, 5);
                    var res = await BrowserWindow.GetPageSourceAsync();
                    while (!string.IsNullOrEmpty(res) && !res.Contains("search-result"))
                    {
                        CancellationToken.ThrowIfCancellationRequested();
                        //res = await BrowserWindow.GetPaginationData(ConstantHelpDetails.LoginPageKeyword, true);
                        res = await BrowserWindow.GetPageSourceAsync();
                        await Task.Delay(2000, CancellationToken);
                        if (counter++ > 30)
                        {
                            break;
                        }
                    }

                    response.Response = res;
                    isRunning = false;
                }
                catch (Exception ex)
                {
                    ex.DebugLog();
                    isRunning = false;
                }
            });

            while (isRunning)
            {
                TimeSpan.FromSeconds(2);
                CancellationToken.ThrowIfCancellationRequested();
            }
            return response;
        }

        public IResponseParameter Scrape(string url)
        {
            var isRunning = true;
            int counter = 0;
            var response = new ResponseParameter();
            Application.Current.Dispatcher.Invoke(async () =>
            {
                try
                {
                    response.Response = await BrowserWindow.GoToCustomUrl(url, 5);
                    var res = await BrowserWindow.GetPageSourceAsync();
                    //while (!string.IsNullOrEmpty(res) && !res.Contains("grid-row space-ptm"))
                    while (string.IsNullOrEmpty(res))
                    {
                        //res = await BrowserWindow.GetPaginationData(ConstantHelpDetails.LoginPageKeyword, true);
                        res = await BrowserWindow.GetPageSourceAsync();
                        await Task.Delay(2000, CancellationToken);
                        if (counter++ > 30)
                        {
                            break;
                        }
                    }
                    await Task.Delay(2000, CancellationToken);
                    res = await BrowserWindow.GetPageSourceAsync();
                    var num = string.Empty;
                    if (res.Contains("txt-large txt-emphasis form-row-label") && res.Contains("reply-panel-reveal-btn-pro"))
                    {
                        BrowserWindow.ClearResources();
                        BrowserWindow.BrowserAct(ActType.ClickById, "reply-panel-reveal-btn-pro", delayAfter: 2);
                        res = await BrowserWindow.GetPageSourceAsync();
                        num = HtmlParseUtility.GetInnerTextFromTagName(res, "strong", "class", "txt-large txt-emphasis form-row-label")?.Trim();
                        if (string.IsNullOrEmpty(num))
                            num = HtmlParseUtility.GetInnerTextFromTagName(res, "span", "class", "txt-large txt-emphasis form-row-label")?.Trim();
                        if (string.IsNullOrEmpty(num))
                            num = HtmlParseUtility.GetInnerTextFromTagName(res, "h2", "class", "seller-phone-number-title")?.Trim();
                        int i = 0;
                        while (!string.IsNullOrEmpty(null) && num.Contains("XXXX") && i++ < 3)
                        {
                            BrowserWindow.Refresh();
                            await Task.Delay(5000, CancellationToken);
                            BrowserWindow.BrowserAct(ActType.ClickById, "reply-panel-reveal-btn-pro", delayAfter: 2);
                            await Task.Delay(5000, CancellationToken);
                            res = await BrowserWindow.GetPageSourceAsync();
                            num = HtmlParseUtility.GetInnerTextFromTagName(res, "strong", "class", "txt-large txt-emphasis form-row-label")?.Trim();
                        }
                    }
                    if (res.Contains("txt-large txt-emphasis form-row-label") && res.Contains("reply-panel-reveal-btn") && !res.Contains("reply-panel-reveal-btn-pro"))
                    {
                        BrowserWindow.BrowserAct(ActType.ClickById, "reply-panel-reveal-btn", delayAfter: 5);
                        res = await BrowserWindow.GetPageSourceAsync();
                        num = HtmlParseUtility.GetInnerTextFromTagName(res, "strong", "class", "txt-large txt-emphasis form-row-label")?.Trim();
                        int j = 0;
                        while (!string.IsNullOrEmpty(null) && num.Contains("XXXX") && j++ < 3)
                        {
                            BrowserWindow.Refresh();
                            await Task.Delay(5000, CancellationToken);
                            BrowserWindow.BrowserAct(ActType.ClickById, "reply-panel-reveal-btn", delayAfter: 5);
                            await Task.Delay(5000, CancellationToken);
                            res = await BrowserWindow.GetPageSourceAsync();
                            num = HtmlParseUtility.GetInnerTextFromTagName(res, "strong", "class", "txt-large txt-emphasis form-row-label")?.Trim();
                        }
                    }
                    if (res.Contains("button button--secondary reveal-button") && res.Contains("reply-panel-reveal-btn"))
                    {
                        BrowserWindow.BrowserAct(ActType.ClickByClass, "button button--secondary reveal-button", delayAfter: 2, clickIndex: 1);
                        await Task.Delay(10000, CancellationToken);
                        res = await BrowserWindow.GetPageSourceAsync();
                        num = HtmlParseUtility.GetInnerTextFromTagName(res, "h2", "class", "seller-phone-number-title")?.Trim();
                        int k = 0;
                        while (!string.IsNullOrEmpty(null) && num.Contains("XXXX") && k++ < 3)
                        {
                            BrowserWindow.Refresh();
                            await Task.Delay(5000, CancellationToken);
                            BrowserWindow.BrowserAct(ActType.ClickByClass, "button button--secondary reveal-button", delayAfter: 2, clickIndex: 1);
                            await Task.Delay(5000, CancellationToken);
                            res = await BrowserWindow.GetPageSourceAsync();
                            num = HtmlParseUtility.GetInnerTextFromTagName(res, "h2", "class", "seller-phone-number-title")?.Trim();
                        }

                    }
                    if (res.Contains("seller-phone-reveal seller-phone-reveal-pro") || res.Contains(" to reveal phone number") && string.IsNullOrEmpty(num))
                    {
                        var listlinks = HtmlParseUtility.GetListInnerHtmlFromTagName(res, "a", "class", "link").ToList();
                        //if(listlinks.Count<=0)
                        //{
                        //    BrowserWindow.ClearResources();
                        //    BrowserWindow.Refresh();
                        //    await Task.Delay(5000, CancellationToken);
                        //    res = await BrowserWindow.GetPageSourceAsync();
                        //    listlinks = HtmlParseUtility.GetListInnerHtmlFromTagName(res, "a", "class", "link").ToList();
                        //}
                        int index = 0;
                        foreach (var link in listlinks)
                        {
                            if (link.Contains("Click<!-- --> to reveal phone number"))
                            {
                                //count = index + count;
                                break;
                            }
                            index++;
                        }
                        BrowserWindow.BrowserAct(ActType.ClickByClass, "link", delayAfter: 2, clickIndex: index);
                        await Task.Delay(5000, CancellationToken);
                        res = await BrowserWindow.GetPageSourceAsync();
                        num = HtmlParseUtility.GetInnerTextFromTagName(res, "h2", "class", "seller-phone-number-title")?.Trim();
                        if (string.IsNullOrEmpty(num))
                            num = HtmlParseUtility.GetInnerTextFromTagName(res, "span", "class", "txt-large txt-emphasis form-row-label")?.Trim();
                        if (string.IsNullOrEmpty(num))
                            num = HtmlParseUtility.GetInnerTextFromTagName(res, "strong", "class", "txt-large txt-emphasis form-row-label")?.Trim();
                    }

                    //if (string.IsNullOrEmpty(num))
                    //{
                    //    var xAndy = await BrowserWindow.GetXAndYAsync(customScriptX: "document.getElementsByClassName('seller-phone')[1].getBoundingClientRect().x",
                    //        customScriptY: "document.getElementsByClassName('seller-phone')[1].getBoundingClientRect().y");
                    //    await Task.Delay(5000, CancellationToken);
                    //    BrowserWindow.MouseClick(xAndy.Key + 65, xAndy.Value + 10);
                    //    await Task.Delay(5000, CancellationToken);
                    //    res = await BrowserWindow.GetPageSourceAsync();
                    //}
                    CancellationToken.ThrowIfCancellationRequested();
                    response.Response = res;
                    isRunning = false;
                }
                catch (Exception ex)
                {
                    ex.DebugLog();
                    isRunning = false;
                }
            });

            while (isRunning)
            {
                TimeSpan.FromSeconds(2);
                CancellationToken.ThrowIfCancellationRequested();
            }

            return response;
        }





        public AdPostResponseHandler PublishAdPost(CreateAdPostInfo createAdPostinfo, GumtreeAccountModel account)
        {
            //for ads post browser visible is not required
            //            Application.Current.Dispatcher.Invoke(async () =>
            //            {
            //                BrowserWindow.Visibility = Visibility.Hidden;
            //#if DEBUG
            //                BrowserWindow.Visibility = Visibility.Visible;
            //#endif
            //                Task.Delay(2000);
            //            });
            AdPostResponseHandler response = null;
            bool isprocessComplated = false;
            Application.Current.Dispatcher.Invoke(async () =>
            {

                response = await publishPost(createAdPostinfo, account);
                isprocessComplated = true;
            });
            while (!isprocessComplated)
            {
                Thread.Sleep(2000);
                //Task.Delay(2000, account.Token);
            }
            return response;

        }
        public async Task<AdPostResponseHandler> publishPost(CreateAdPostInfo createAdPostinfo, GumtreeAccountModel account)
        {
            bool isposted = false;
            AdPostResponseHandler response = null;
            try
            {
                try
                {
                    CancellationToken.ThrowIfCancellationRequested();
                    await BrowserWindow.GoToCustomUrl("https://www.gumtree.com/postad/category", 10);
                    if (int.TryParse((await BrowserWindow.ExecuteScriptAsync($"[...document.querySelectorAll('button,input[type=\"button\"]')].filter(x=>x.textContent==='No thanks'||x.value==='No thanks').length"))?.Result?.ToString(), out int lengthClose) && lengthClose > 0)
                        await BrowserWindow.ExecuteScriptAsync($"[...document.querySelectorAll('button,input[type=\"button\"]')].filter(x=>x.textContent==='No thanks'||x.value==='No thanks')[0].click()",delayInSec:3);
                    
                    CancellationToken.ThrowIfCancellationRequested();
                    // Mouse click in perticular place for focus and entering category
                    KeyValuePair<int, int> xAndY = await BrowserWindow.GetXAndYAsync(customScriptX: $"document.querySelectorAll('input[id=\"post-ad_title-suggestion\"]')[0].getBoundingClientRect().x",
                               customScriptY: $"document.querySelectorAll('input[id=\"post-ad_title-suggestion\"]')[0].getBoundingClientRect().y");
               //     var xAndY = await BrowserWindow.GetXAndYAsync(AttributeType.Id, "post-ad_title-suggestion");
                    await BrowserWindow.MouseClickAsync(xAndY.Key + RandomUtilties.GetRandomNumber(40, 30), xAndY.Value + RandomUtilties.GetRandomNumber(25,20),delayAfter:1);
                    await BrowserWindow.MouseClickAsync(xAndY.Key + RandomUtilties.GetRandomNumber(40, 30), xAndY.Value + RandomUtilties.GetRandomNumber(25,20),delayAfter:3);
                    await BrowserWindow.CopyPasteContentAsync(createAdPostinfo.Keyword, 86, delayAtLast: 5);
                    await BrowserWindow.PressEnterKey();
                    await Task.Delay(8000, account.Token);

                    //for selecting category using suggestion values

                    KeyValuePair<int, int> categoryxAndY = await BrowserWindow.GetXAndYAsync(customScriptX: $"[...document.querySelectorAll('button')].filter(x=>x.textContent?.startsWith(\"Desks & Tables\"))[0].getBoundingClientRect().x",
                              customScriptY: $"[...document.querySelectorAll('button')].filter(x=>x.textContent?.startsWith(\"Desks & Tables\"))[0].getBoundingClientRect().y");
                   // BrowserWindow.BrowserAct(ActType.ClickByClass, "space-mts btn-link media-img-ext", delayAfter: 4, clickIndex: 0);
                    await BrowserWindow.MouseClickAsync(categoryxAndY.Key + 30, categoryxAndY.Value + 15, delayAfter: 5);
                    CancellationToken.ThrowIfCancellationRequested();
                    //fill ads deails 
                    response = await FillFormPostDetails(createAdPostinfo, account, response, isposted);
                }
                catch (Exception e)
                {
                }
            }
            catch (OperationCanceledException)
            {
            }


            return response;

        }

        public async Task ClickOrScrollToViewAndClick(string script, string destinationUrl = "", int timetoWait = 3, bool isLoadSource = false)
        {
            try
            {
                var elementLocation = await BrowserWindow.GetXAndYAsync(customScriptX: $"{script}.getBoundingClientRect().x", customScriptY: $"{script}.getBoundingClientRect().y");

                if (elementLocation.Key != 0 && elementLocation.Value != 0 && (elementLocation.Value < 100 || elementLocation.Value > ScreenResolution.Value - 250))
                {
                    await BrowserWindow.ExecuteScriptAsync($"{script}.scrollIntoViewIfNeeded()", delayInSec: 4);
                    elementLocation = await BrowserWindow.GetXAndYAsync(customScriptX: $"{script}.getBoundingClientRect().x", customScriptY: $"{script}.getBoundingClientRect().y");

                }
                if (elementLocation.Value > 100 && elementLocation.Value < ScreenResolution.Value - 250)
                    BrowserWindow.MouseClick(elementLocation.Key + 21, elementLocation.Value + 17, delayAfter: timetoWait);
                else
                {
                    if (string.IsNullOrEmpty(destinationUrl))
                        BrowserWindow.ExecuteScript($"{script}.click()", timetoWait);
                    else
                        await BrowserWindow.GoToCustomUrl(destinationUrl, timetoWait);
                }
                if (isLoadSource && ((elementLocation.Key != 0 && elementLocation.Value != 0) || (!string.IsNullOrEmpty(destinationUrl))))
                    await LoadSource();
            }
            catch (Exception e) { e.DebugLog(); }
        }
        public async Task LoadSource(int timesec = 15)
        {
            DateTime currentTime = DateTime.Now;
            string pageSource;
            do
            {
                await Task.Delay(TimeSpan.FromSeconds(2), CancellationToken);
                pageSource = await BrowserWindow.GetPageSourceAsync();
                CancellationToken.ThrowIfCancellationRequested();
            } while ((!BrowserWindow.IsLoaded && (DateTime.Now - currentTime).TotalSeconds < timesec + 15) || (string.IsNullOrEmpty(pageSource) && (DateTime.Now - currentTime).TotalSeconds < timesec));

        }

        private async Task<AdPostResponseHandler> FillFormPostDetails(CreateAdPostInfo createAdPostinfo, GumtreeAccountModel account, AdPostResponseHandler response, bool isposted)
        {
            var pageSource = string.Empty;
            //for entering postal code
            try
            {
                try
                {
                    CancellationToken.ThrowIfCancellationRequested();
                    var postcode= (await BrowserWindow.ExecuteScriptAsync($"[...document.querySelectorAll('input[type=\"text\"]')].filter(x=>x.id==='post-ad_postcode')[0].value"))?.Result?.ToString()??"";
                    if (string.IsNullOrEmpty(postcode)||postcode!=createAdPostinfo.PostalCode)
                    {
                        BrowserWindow.BrowserAct(ActType.EnterValueById, "post-ad_postcode", 5, 5, createAdPostinfo.PostalCode);
                        BrowserWindow.BrowserAct(ActType.ClickById, "update_postcode_location", delayBefore: 2, delayAfter: 2);
                        await Task.Delay(5000, account.Token);
                    }

                    //select seller type
                //    BrowserWindow.BrowserAct(ActType.ClickById, "seller-type-group1", delayBefore: 2, delayAfter: 2);
                    //await Task.Delay(2000, account.Token);

                    //after selecetion trade or private  
                    //choose for -Not road registered? Post your ad in Other vehicles
                    pageSource = await BrowserWindow.GetPageSourceAsync();
                    if (pageSource.Contains("Not road registered? Post your ad"))
                    {
                        await BrowserWindow.ExecuteScriptAsync($"document.getElementsByClassName('grid-col-12 space-mbxs')[1].scrollIntoViewIfNeeded()");
                        await Task.Delay(5000, account.Token);
                        var xAndY1 = await BrowserWindow.GetXAndYAsync(AttributeType.ClassName, "grid-col-12 space-mbxs", index: 1);
                        await BrowserWindow.MouseClickAsync(xAndY1.Key + 345, xAndY1.Value + 20);
                        await Task.Delay(5000, account.Token);
                    }
                    var tempXY= await BrowserWindow.GetXAndYAsync(customScriptX: $"[...document.querySelectorAll('input[type=\"text\"]')].filter(x=>x.id?.includes(\"post-ad_title\")||x.name?.includes(\"title\"))[0].getBoundingClientRect().x", customScriptY: $"[...document.querySelectorAll('input[type=\"text\"]')].filter(x=>x.id?.includes(\"post-ad_title\")||x.name?.includes(\"title\"))[0].getBoundingClientRect().y");
                    if (tempXY.Key != 0 && tempXY.Value != 0)
                    {
                        await BrowserWindow.ExecuteScriptAsync($"[...document.querySelectorAll('input[type=\"text\"]')].filter(x=>x.id?.includes(\"post-ad_title\")||x.name?.includes(\"title\"))[0].scrollIntoViewIfNeeded()", delayInSec: 4);
                        tempXY = await BrowserWindow.GetXAndYAsync(customScriptX: $"[...document.querySelectorAll('input[type=\"text\"]')].filter(x=>x.id?.includes(\"post-ad_title\")||x.name?.includes(\"title\"))[0].getBoundingClientRect().x", customScriptY: $"[...document.querySelectorAll('input[type=\"text\"]')].filter(x=>x.id?.includes(\"post-ad_title\")||x.name?.includes(\"title\"))[0].getBoundingClientRect().y");
                    }
                    else
                    {
                        await BrowserWindow.ExecuteScriptAsync($"[...document.querySelectorAll('input[type=\"text\"]')].filter(x=>x.id?.includes(\"post-ad_title\")||x.name?.includes(\"title\"))[1].scrollIntoViewIfNeeded()", delayInSec: 4);
                        tempXY = await BrowserWindow.GetXAndYAsync(customScriptX: $"[...document.querySelectorAll('input[type=\"text\"]')].filter(x=>x.id?.includes(\"post-ad_title\")||x.name?.includes(\"title\"))[1].getBoundingClientRect().x", customScriptY: $"[...document.querySelectorAll('input[type=\"text\"]')].filter(x=>x.id?.includes(\"post-ad_title\")||x.name?.includes(\"title\"))[1].getBoundingClientRect().y");
                    }
                    await BrowserWindow.MouseClickAsync(tempXY.Key + 17, tempXY.Value + 20,delayAfter: 2);
                    await BrowserWindow.CopyPasteContentAsync(createAdPostinfo.AdTitle, 86, delayAtLast: 3);
                    CancellationToken.ThrowIfCancellationRequested();
                    //post images          
                    var imagelist = new List<string>();
                    imagelist = new List<string>();
                    if (!string.IsNullOrEmpty(createAdPostinfo.ImagePath))
                    {
                        var tmplist = Regex.Split(createAdPostinfo.ImagePath, ",");
                        tmplist.ForEach(x =>
                        {
                            imagelist.Add(x?.Trim());
                        });
                    }
                    if (imagelist.Count > 0)
                    {
                        var _pathList=await Utilities.DownloadMediaFilesAsync(createAdPostinfo.Id, imagelist);
                        BrowserWindow.ChooseFileFromDialog(pathList: _pathList);
                        await Task.Delay(5000, account.Token);
                        await ClickOrScrollToViewAndClick("[...document.querySelectorAll('div>a[role=\"button\"]')][0]");
                        await Task.Delay(_pathList.Count * 5000, account.Token);
                    }
                    await ClickOrScrollToViewAndClick("[...document.querySelectorAll('textarea')].filter(x=>x.id?.includes(\"description\")||x.name?.includes(\"description\"))[0]");
                    await BrowserWindow.CopyPasteContentAsync(createAdPostinfo.Description, 86, delayAtLast: 4);
                    CancellationToken.ThrowIfCancellationRequested();
                    await ClickOrScrollToViewAndClick("[...document.querySelectorAll('input[type=\"number\"]')].filter(x=>x.id?.includes(\"price\")||x.name?.includes(\"attributes[price]\"))[0]");
                    //entering price
                    await BrowserWindow.CopyPasteContentAsync(createAdPostinfo.Price, 86, delayAtLast: 2);

                    //select and enter phone number
                    if (!string.IsNullOrEmpty(createAdPostinfo.PhoneNumber))
                    {
                        await ClickOrScrollToViewAndClick("[...document.querySelectorAll('button[data-testid=\"add-link-btn\"]')][0]");
                        await ClickOrScrollToViewAndClick("document.getElementById('post-ad_contactTelephone')");
                        //entering price
                        await BrowserWindow.CopyPasteContentAsync(createAdPostinfo.PhoneNumber, 86, delayAtLast: 2);
                    }
                    //submit post           
                    await ClickOrScrollToViewAndClick("[...document.querySelectorAll('button[type=\"submit\"]')].filter(x=>x.id?.includes(\"submit-button-2\")||x.name?.includes(\"submitButton\"))[0]" ,isLoadSource: true) ;
                    await Task.Delay(5000, account.Token);
                    pageSource = await BrowserWindow.GetPageSourceAsync();

                    try
                    {
                        Directory.Delete(Path.Combine(Path.GetTempPath(), createAdPostinfo.Id), true);
                    }
                    catch
                    {
                        // ignore cleanup failure
                    }
                }
                catch (Exception ex)
                {
                    ex.DebugLog();
                }
            }
            catch (OperationCanceledException)
            {
            }
            return new AdPostResponseHandler(new ResponseParameter { Response = pageSource });
        }


    }
}