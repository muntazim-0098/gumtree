using CefSharp;
using CommonServiceLocator;
using EmbeddedBrowser;
using GumtreeAUSCore.AusResponseHandler;
using GumtreeAUSCore.AusUtility;
using GumtreeDominatorCore;
using GumtreeDominatorCore.CaptchaSolver;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Enums.EmbeddedBrowser;
using GumtreeDominatorCore.FileManagers;
using GumtreeDominatorCore.Interfaces;
using GumtreeDominatorCore.Models;
using GumtreeDominatorCore.Models.AusModel;
using GumtreeDominatorCore.Models.Ukmodel;
using GumtreeDominatorCore.Request;
using GumtreeDominatorCore.Utility;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace GumtreeAUSCore.AusLibrary.BrowserManager
{
    public interface IAusBrowserManager : IBrowserManager
    {
        BrowserWindow BrowserWindow { get; set; }
        CancellationToken CancellationToken { get; set; }
        IResponseParameter LoginResponse(GumtreeAccountModel account);
        void CloseBrowser(GumtreeAccountModel account);
        IResponseParameter GetPagination(string url);
      //  IResponseParameter Scrape(string url);
        IResponseParameter Scrape(string url,GumtreeAccountModel GumtreeDominator);
        AusAdPostResponseHandler PublishAdPost(AusCreateAdPostInfo createPostInfo, GumtreeAccountModel gumtreeAccountModel);
    }
    public class AusBrowserManager : IAusBrowserManager
    {
        public BrowserWindow BrowserWindow { get; set; }
        public CancellationToken CancellationToken { get; set; }

        public AusBrowserManager()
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
               await AusBrowserLogin(account);
               

            }).Wait();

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

       
        private async Task AusBrowserLogin(GumtreeAccountModel account)
        {
            var last3Min1 = DateTime.Now.AddMinutes(2);
            while (!BrowserWindow._isLoggedIn)
            {
                try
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

                    if (getPageText.Contains("btn-submit-login") && !getPageText.Contains("Your username or password is incorrect"))
                    {
                        BrowserWindow.BrowserAct(ActType.EnterValueById, "login-email", 1, 1,
                            account.AccountBaseModel.UserName);
                    }
                    if (getPageText.Contains("btn-submit-login") && !getPageText.Contains("Your username or password is incorrect"))
                    {
                        BrowserWindow.BrowserAct(ActType.EnterValueById, "login-password", 1, 1,
                            account.AccountBaseModel.Password);

                        BrowserWindow.BrowserAct(ActType.ClickById, "btn-submit-login", 0, 0);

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
                        if ((result.Contains("Sorry, this email and password combination is not known. Please try again.") ||                            
                            result.Contains("Sorry, there appears to be an issue with your account, please")
                            || result.Contains("There was a problem in verifying Recaptcha. Please confirm your email and password and select the Recaptcha tickbox again.")))
                        {
                            account.AccountBaseModel.Status = AccountStatus.InvalidCredentials;
                            account.IsUserLoggedIn = false;
                            break;
                        }
                        if (!string.IsNullOrEmpty(result) && result.Contains("userSignedIn: true") && result.Contains("Sign Out"))
                        {
                            account.IsUserLoggedIn = true;
                            if (account.Cookies.Count <= 0)
                                await BrowserWindow.SaveCookies();

                            BrowserWindow._isLoggedIn = true;
                            BrowserWindow.LoadPostPage(account.IsUserLoggedIn);
                        }
                    }
                   
                    await CheckForFirstTimeLogin(account);

                    account.Token.ThrowIfCancellationRequested();
                    await Task.Delay(2000, account.Token);

                    if (account.IsUserLoggedIn)
                        break;
                }
                catch (OperationCanceledException)
                {
                }
            }
        }
        /// <summary>
        /// this method is use to check for first time login
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        private async Task CheckForFirstTimeLogin(GumtreeAccountModel account)
        {
            account.Token.ThrowIfCancellationRequested();
            try
            {                         
                var PageSource = await BrowserWindow.GetPageSourceAsync();
                if (!PageSource.Contains("userSignedIn: true") && !PageSource.Contains("Sign Out") && PageSource.Contains("svg svg-home header__primary-link-icon"))
                {                    
                       BrowserWindow.GoToCustomUrl(ConstantVariable.GumtreeAusLoginUrl, 5);                   
                   
                    Thread.Sleep(2000);
                }
            }
            catch (OperationCanceledException)
            {
            }
        }

        public IResponseParameter GetPagination(string url)
        {
            //for pagination and scraping browser visible is not required
            Application.Current.Dispatcher.Invoke(async () => {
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
                    while (!res.Contains("user-ad-collection-new-design__wrapper--row"))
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
       
        /// <summary>
        /// This method is use to scrape details for single url, and solve captcha for mobile number
        /// </summary>
        /// <param name="url"></param>
        /// <param name="GumtreeAccountModel"></param>
        /// <returns></returns>
        public IResponseParameter Scrape(string url,GumtreeAccountModel GumtreeAccountModel)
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
                    while (!string.IsNullOrEmpty(res) && !res.Contains("vip-ad__container"))
                    {                       
                        res = await BrowserWindow.GetPageSourceAsync();
                        await Task.Delay(2000, CancellationToken);
                        if (counter++ > 50)
                        {
                            break;
                        }
                    }
                    if (res.Contains("Show All"))
                    {
                       
                        BrowserWindow.BrowserAct(ActType.ClickByClass, "Button__button--2NsdC Button__buttonBasic--3CSBx Button__buttonSmall--3RPut Button__buttonFullWidth--21D0P Button__buttonPrimaryOutline--1y4Bn Button-cars__button--xkQLm Button-cars__buttonPrimaryOutline--1Hn78 vip-ad-attributes__expand-btn", delayAfter: 2);
                        res = await BrowserWindow.GetPageSourceAsync();
                    }
                    if (res.Contains("vip-ad-description__more-icon"))
                    {
                    
                        BrowserWindow.BrowserAct(ActType.ClickByClass, "Button__button--2NsdC Button__buttonBasic--3CSBx undefined Button__buttonBase--3YR6h Button-cars__button--xkQLm undefined vip-ad-description__more-button", delayAfter: 2);
                        res = await BrowserWindow.GetPageSourceAsync();
                    }
                    await Task.Delay(2000, CancellationToken);
                    res = await BrowserWindow.GetPageSourceAsync();
                    var num = string.Empty;
                    if (res.Contains("reveal-phone-number__phone-number-text") && res.Contains("Show number"))
                    {

                        var buttonRaw = HtmlParseUtility.GetInnerHtmlFromTagName(res, "div", "class", "reveal-phone-number");
                        if (string.IsNullOrEmpty(buttonRaw))
                            buttonRaw = HtmlParseUtility.GetInnerHtmlFromTagName(res, "div", "class", "reveal-phone-number reply-to-seller-widget__phone");
                        var ButtonClassName = HtmlParseUtility.GetAttributeValueFromTagName(buttonRaw, "button", "type", "button", "class");
                        BrowserWindow.BrowserAct(ActType.ClickByClass, ButtonClassName, delayAfter: 2, clickIndex: 0);
                        res = await BrowserWindow.GetPageSourceAsync();
                        if (!res.Contains("googleReCaptcha challenge-form__field"))
                        {
                            BrowserWindow.BrowserAct(ActType.ClickByClass, ButtonClassName, delayAfter: 2, clickIndex: 2);
                        }
                        res = await BrowserWindow.GetPageSourceAsync();
                        if (res.Contains("googleReCaptcha challenge-form__field"))
                        {
                            res = await SolveCaptcha(res, url, GumtreeAccountModel);
                            Task.Delay(2000, CancellationToken);
                        }
                    }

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

        private async Task<string> SolveCaptcha(string res,string siteurl, GumtreeAccountModel GumtreeAccountModel)
        {
            var genericFileManager = ServiceLocator.Current.GetInstance<IGenericFileManager>();
            var imageCaptchaServicesModel = genericFileManager.GetModel<DominatorHouseCore.Models.Config.ImageCaptchaServicesModel>(ConstantVariable.GetImageCaptchaServicesFile());
            var tempsite = Utilities.GetBetween(res, "googleReCaptcha__container googleReCaptcha__container--left", "Recaptcha is invalid");
            var source = Utilities.GetBetween(tempsite, "src=\"", "\" width=\"");
            //var source = Utilities.GetBetween(res, "title=\"recaptcha challenge\" src=\"", "\" name=");
            
            siteurl = System.Net.WebUtility.HtmlDecode(source);            
            var key = Utilities.GetBetween(siteurl, "&k=", "&");
            key = "6Lc4ATUUAAAAAGhFgdqfrvYQOXryqRbTK4k6H_wi";
            ImageTypersHelper imagetyperz = new ImageTypersHelper(imageCaptchaServicesModel.Token.ToString());
            var captchaid = imagetyperz.SubmitSiteKey(siteurl, key);
            string captcharesponse = imagetyperz.GetGResponseCaptcha(captchaid,"");
            BrowserWindow.BrowserAct(ActType.EnterValueById, "g-recaptcha-response", value: captcharesponse, delayAfter: 2);

            await BrowserWindow.ExecuteScriptAsync($"document.getElementById('g-recaptcha-response').value = '{captcharesponse}'");
          
            //get value of submit class name and submit captcha
            var buttonRaw = HtmlParseUtility.GetInnerHtmlFromTagName(res, "form", "class", "challenge-form");
            var ButtonClassName = HtmlParseUtility.GetAttributeValueFromTagName(buttonRaw,"button","type","submit","class");
         
            BrowserWindow.BrowserAct(ActType.ClickByClass, ButtonClassName, 0, 0);
            await Task.Delay(5000);
            res = await BrowserWindow.GetPageSourceAsync();
            return res;
        }

        /// <summary>
        /// This method is use to Publish Aus ads
        /// </summary>
        /// <param name="createPostInfo"></param>
        /// <param name="gumtreeAccountModel"></param>
        /// <returns></returns>
        public AusAdPostResponseHandler PublishAdPost(AusCreateAdPostInfo createPostInfo, GumtreeAccountModel gumtreeAccountModel)
        {
            //for ad post browser visible is not required
            Application.Current.Dispatcher.Invoke(async () => {
                BrowserWindow.Visibility = Visibility.Hidden;
#if DEBUG
                BrowserWindow.Visibility = Visibility.Visible;
#endif
                Task.Delay(2000);
            });
            AusAdPostResponseHandler response = null;
            bool isProcessCompleted = false;
            Application.Current.Dispatcher.Invoke(async () => {
                response = await PublishPost(createPostInfo, gumtreeAccountModel);
                isProcessCompleted = true;
            });
            while(!isProcessCompleted)
            {
                Thread.Sleep(2000);
            }
            return response;
        }

        private async Task<AusAdPostResponseHandler> PublishPost(AusCreateAdPostInfo createPostInfo, GumtreeAccountModel account)
        {
            AusAdPostResponseHandler response = null;
            var maincategoryid = string.Empty;
            try
            {
                try
                {
                    CancellationToken.ThrowIfCancellationRequested();
                    await BrowserWindow.GoToCustomUrl("https://www.gumtree.com.au/p-post-ad.html");
                    Task.Delay(2000, account.Token).Wait();
                    var pageSource = await BrowserWindow.GetPageSourceAsync();

                    //if it draft ads and wants to start again 
                    if (pageSource.Contains("delete draft and start again"))
                    {
                        await BrowserWindow.ExecuteScriptAsync($"document.getElementsByClassName('notification__message')[0].getElementsByTagName('strong')[0].click()");
                        Task.Delay(5000, account.Token).Wait();
                    }
                    CancellationToken.ThrowIfCancellationRequested();
                    //Get xandy location and enter category for select main category and sub category
                    var XandYForCategory = await BrowserWindow.GetXAndYAsync(AttributeType.Id, "title");
                    await BrowserWindow.MouseClickAsync(XandYForCategory.Key + 5, XandYForCategory.Value + 5);
                    BrowserWindow.BrowserAct(ActType.EnterValueById, "title", 0, 0, createPostInfo.Primarycategory);
                    BrowserWindow.BrowserAct(ActType.ClickByClass, "button button--primary category-suggestion__title-button", clickIndex: 0);
                    await Task.Delay(13000, account.Token);
                    pageSource = await BrowserWindow.GetPageSourceAsync();

                    //get  main category list
                    await BrowserWindow.ExecuteScriptAsync($"document.getElementById('{createPostInfo.PrimarycategoryCode}').click()");
                    //SelectMainCategory(pageSource, createPostInfo);
                    Task.Delay(3000, account.Token).Wait();
                    CancellationToken.ThrowIfCancellationRequested();
                    //get sub category list

                    await BrowserWindow.ExecuteScriptAsync($"document.getElementById('{createPostInfo.SecondarycategoryCode}').click()");
                    //pageSource = await BrowserWindow.GetPageSourceAsync();
                    //SelectSubCategory(pageSource, createPostInfo);
                    Task.Delay(2000, account.Token).Wait();
                    //if again asking for select category 
                    //then it select default first category which shown in category list
                    //pageSource = await BrowserWindow.GetPageSourceAsync();
                    //if (pageSource.Contains("Select a category in") && pageSource.Contains(createPostInfo.Secondarycategory.Replace("&", "&amp;")))
                    //{
                    //    SelectNextCategoryAfterSubCategory(pageSource);
                    //    Task.Delay(3000, account.Token).Wait();
                    //}
                    await BrowserWindow.ExecuteScriptAsync($"document.getElementById('{createPostInfo.TertiarycategoryCode}').click()");
                    Task.Delay(2000, account.Token).Wait();

                    //if its showing please select option 
                    pageSource = await BrowserWindow.GetPageSourceAsync();
                    if (pageSource.Contains("Please select an option") && pageSource.Contains("Select a category"))
                    {
                        if(createPostInfo.ForSaleOrBuy== "ForSale")
                            await BrowserWindow.ExecuteScriptAsync($"document.getElementById('typ_OFFER').click()");
                        else
                            await BrowserWindow.ExecuteScriptAsync($"document.getElementById('typ_WANTED').click()");
                    }
                    Task.Delay(2000, account.Token).Wait();
                    CancellationToken.ThrowIfCancellationRequested();
                    //Fill all details after selection category
                    response = await FillPostAdDetailsForm(createPostInfo, account, response);
                    Task.Delay(2000, account.Token).Wait();

                }
                catch (Exception ex)
                {
                    ex.DebugLog();
                }
            }
            catch (OperationCanceledException)
            {
            }
            return response;
        }

        private async Task<AusAdPostResponseHandler> FillPostAdDetailsForm(AusCreateAdPostInfo createPostInfo, GumtreeAccountModel account, AusAdPostResponseHandler response)
        {
            var PageSource = string.Empty;
            try
            {
                try
                {
                    PageSource = await BrowserWindow.GetPageSourceAsync();
                    await Task.Delay(2000, account.Token);
                    if (!PageSource.Contains("Business name"))
                        await BrowserWindow.ExecuteScriptAsync($"document.getElementById('title').value='{createPostInfo.AdTitle}'");
                    else
                        await BrowserWindow.ExecuteScriptAsync($"document.getElementById('postad-title').value='{createPostInfo.AdTitle}'");
                    await Task.Delay(2000, account.Token);
                    await BrowserWindow.ExecuteScriptAsync($"document.getElementById('pstad-price').value='{createPostInfo.Price}'");
                    await Task.Delay(2000, account.Token);

                    CancellationToken.ThrowIfCancellationRequested();
                    PageSource = await BrowserWindow.GetPageSourceAsync();
                    var defaultconditionid = Utilities.GetBetween(PageSource, "\"attr\":{\"", ".pay") + ".condition_s";
                    //select default condition
                    await BrowserWindow.ExecuteScriptAsync($"document.getElementById('{defaultconditionid}').value='new'");
                    Task.Delay(2000, account.Token).Wait();
                    await BrowserWindow.ExecuteScriptAsync($"document.getElementById('pstad-descrptn').value='{createPostInfo.Description}'");
                    Task.Delay(2000, account.Token).Wait();

                    //upload images
                    var imagelist = new List<string>();
                    imagelist = new List<string>();
                    if (!string.IsNullOrEmpty(createPostInfo.ImagePath))
                    {
                        var tmplist = Regex.Split(createPostInfo.ImagePath, "<:>");
                        tmplist.ForEach(x =>
                        {
                            imagelist.Add(x?.Trim());
                        });
                    }
                    if (imagelist.Count > 0)
                    {
                        var _pathList = await Utilities.DownloadMediaFilesAsync(createPostInfo.Id, imagelist);
                        BrowserWindow.ChooseFileFromDialog(pathList: _pathList);
                        await Task.Delay(5000, account.Token);
                        await BrowserWindow.ExecuteScriptAsync("document.getElementById('loaded-files').scrollIntoView()");
                        await Task.Delay(5000, account.Token);
                        var xandy1 = BrowserWindow.GetXAndY(AttributeType.ClassName, "c-green-button c-rounded-corners5 c-large upload_btn button button--primary");
                        await BrowserWindow.MouseClickAsync(xandy1.Key + 5, xandy1.Value + 5);
                        await Task.Delay(_pathList.Count* 5000, account.Token);

                    }
                    CancellationToken.ThrowIfCancellationRequested();
                    await BrowserWindow.ExecuteScriptAsync($"document.getElementById('postad-phonenumber').value='+61{createPostInfo.PhoneNumber}'");
                    Task.Delay(2000, account.Token).Wait();

                    await BrowserWindow.ExecuteScriptAsync($"document.getElementById('pstad-map-address').scrollIntoView()");
                    await Task.Delay(15000, account.Token);
                    var xandy = await BrowserWindow.GetXAndYAsync(AttributeType.Id, "pstad-map-address");
                    await BrowserWindow.MouseClickAsync(xandy.Key + 5, xandy.Value - xandy.Value);
                    await Task.Delay(5000, account.Token);
                    BrowserWindow.PressCombinedKey(131072, 65);
                    await Task.Delay(8000, account.Token);
                    await BrowserWindow.EnterCharsAsync(createPostInfo.Location, 0.10, delayAtLast: 2, delayBefore: 2);
                    Task.Delay(5000, account.Token).Wait();

                    //shift+down arrow key
                    await BrowserWindow.PressCombinedKey(16, 40);
                    Task.Delay(5000, account.Token).Wait();

                    //enter key
                    BrowserWindow.PressAnyKey(winKeyCode: 13);

                    //select suggest first location
                    await BrowserWindow.ExecuteScriptAsync("document.getElementsByClassName('pac-item')[0].click()");

                    Task.Delay(4000, account.Token).Wait();
                    CancellationToken.ThrowIfCancellationRequested();
                    //await BrowserWindow.ExecuteScriptAsync($"document.getElementById('postad-website').value='{createPostInfo.Website}'");
                    //await Task.Delay(2000, account.Token);

                    //final submit post ad 
                    await BrowserWindow.ExecuteScriptAsync("document.getElementById('pstad-frmsubmit').click()");
                    await Task.Delay(15000, account.Token);
                    PageSource = await BrowserWindow.GetPageSourceAsync();
                    try
                    {
                        Directory.Delete(Path.Combine(Path.GetTempPath(), createPostInfo.Id), true);
                    }
                    catch
                    {
                        // ignore cleanup failure
                    }

                }
                catch (Exception)
                {
                }
            }
            catch (OperationCanceledException)
            {
            }
            return new AusAdPostResponseHandler(new ResponseParameter { Response=PageSource});
        }

        private async void SelectMainCategory(string pageSource, AusCreateAdPostInfo createPostInfo)
        {
            var maincategoryid = string.Empty;
            var listofmaincategories = HtmlAgilityHelper.GetListHtmlFromClassName(pageSource, "categoryselector__link p-pstctgry-lnk-ctgry");
            foreach (var listmaincategory in listofmaincategories)
            {
                var category = listmaincategory.Replace("&amp;", "&").ToString();
                if (category.Contains(createPostInfo.Primarycategory))
                {
                    maincategoryid = Utilities.GetBetween(category, "<a id=\"", "\" class");
                    break;
                }
            }
            await BrowserWindow.ExecuteScriptAsync($"document.getElementById('{maincategoryid}').click()");
        }
        private async void SelectSubCategory(string pageSource, AusCreateAdPostInfo createPostInfo)
        {
            string subcategoryid = string.Empty;
            var listofsubcategories = HtmlAgilityHelper.GetListHtmlFromClassName(pageSource, "j-cat-li categoryselector__item");
            foreach (var listmaincategory in listofsubcategories)
            {
                var subcategory = listmaincategory.Replace("&amp;", "&").ToString();
                if (subcategory.Contains(createPostInfo.Secondarycategory))
                {
                    subcategoryid = Utilities.GetBetween(subcategory, "id=\"", "\"");
                    break;
                }
            }
            if(string.IsNullOrEmpty(subcategoryid))
                subcategoryid = Utilities.GetBetween(listofsubcategories[0], "id=\"", "\"");
            await BrowserWindow.ExecuteScriptAsync($"document.getElementById('{subcategoryid}').click()");
        }
        /// <summary>
        /// this method is use for select optional category
        /// </summary>
        /// <param name="pageSource"></param>
        private async void SelectNextCategoryAfterSubCategory(string pageSource)
        {
            try
            {
                string nextcategoryid = string.Empty;
                var listofsubcategories = HtmlAgilityHelper.GetListHtmlFromClassName(pageSource, "j-cat-leaf categoryselector__item");
                if(listofsubcategories.Count<=0)
                {
                    listofsubcategories = HtmlAgilityHelper.GetListHtmlFromClassName(pageSource, "category-selector-list categoryselector__list");
                    listofsubcategories = HtmlAgilityHelper.GetListHtmlFromClassName(listofsubcategories[1], "j-cat-li categoryselector__item");
                }
                   
                nextcategoryid = Utilities.GetBetween(listofsubcategories[0], "id=\"", "\"");

                await BrowserWindow.ExecuteScriptAsync($"document.getElementById('{nextcategoryid}').click()");
            }
            catch (Exception)
            {
            }
        }
    }
}
