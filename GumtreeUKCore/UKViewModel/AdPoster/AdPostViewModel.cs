using GumtreeDominatorCore;
using GumtreeDominatorCore.Command;
using GumtreeDominatorCore.Diagnostics.Helpers;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.LogHelper;
using GumtreeDominatorCore.Models;
using GumtreeDominatorCore.Models.Ukmodel;
using GumtreeDominatorCore.Utility;
using GumtreeDominatorUIUtility.CustomControls;
using GumtreeUKCore.UKModel;
using MahApps.Metro.Controls.Dialogs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace GumtreeUKCore.UKViewModel.AdPoster
{
    public class AdPostViewModel : BindableBase
    {
        private AdPostModel _adPostModel=new AdPostModel();

        public AdPostModel AdPostModel
        {
            get { return _adPostModel; }
            set {SetProperty(ref _adPostModel , value); }
        }

        private ObservableCollection<CreateAdPostInfo> _ListAdinfo = new ObservableCollection<CreateAdPostInfo>();

        public ObservableCollection<CreateAdPostInfo> ListAdInfo
        {
            get { return _ListAdinfo; }
            set { SetProperty(ref _ListAdinfo, value); }
        }

        public List<string> AdCollection { get; set; } = new List<string>();

        public AdPostModel Model => AdPostModel;


        public ICommand AddAdPostCommand { get; set; }     
        public ICommand ImportadCommand { get; set; }
        public ICommand DeleteMultipleAdCommand { get; set; }

        private ModuleSettingsUserControl<AdPostViewModel, AdPostModel> ModuleSettingsUserControl { get; set; }

        public AdPostViewModel()
        {
            AdPostModel.JobConfiguration = new JobConfiguration
            {
                ActivitiesPerJobDisplayName =
                  Application.Current.FindResource("LangKeyNumberOfAdPostPerJob")?.ToString(),
                ActivitiesPerHourDisplayName =
                  Application.Current.FindResource("LangKeyNumberOfAdPostPerHour")?.ToString(),
                ActivitiesPerDayDisplayName =
                  Application.Current.FindResource("LangKeyNumberOfAdPostPerDay")?.ToString(),
                ActivitiesPerWeekDisplayName =
                  Application.Current.FindResource("LangKeyNumberOfAdPostPerWeek")?.ToString(),
                IncreaseActivityDisplayName = Application.Current.FindResource("LangKeyMaxAdPostPerDay")?.ToString(),
                RunningTime = RunningTimes.DayWiseRunningTimes,
                Speeds = Enum.GetNames(typeof(ActivitySpeed)).ToList()
            };

            AddAdPostCommand = new BaseCommand<object>(sender => true, ExecuteAdPost);
            ImportadCommand = new BaseCommand<object>(sender => true, ExecuteImportFromCsv);
           // DeleteMultipleAdCommand = new BaseCommand<object>(sender => true, ExecuteDeleteCommand);

        }
              

        private void ExecuteImportFromCsv(object obj)
        {
            AdPostModel.ObsCreateAdPostInfo.Clear();
            AdPostModel.ListAdInfo.Clear();
            AdPostModel.LstImportAccount.Clear();
            AdPostModel.LstImportAccount.AddRange(FileUtilities.FileBrowseAndReader());
            if(AdPostModel.LstImportAccount.Count!=0)
            {
               
                foreach (var adDetails in AdPostModel.LstImportAccount)
                {
                    var iterCount = 0;
                    try
                    {
                        var postAds = adDetails.Replace("\t", "<>");
                        if (postAds.Contains("Account Name") && postAds.Contains("Category"))
                            continue;
                        var splitList = postAds.Split(new[] { "<>" }, StringSplitOptions.None).Select(x => x.Trim()).ToList();
                        var accountName = splitList[0]?.ToString();
                        var keyword = splitList[1]?.ToString();
                        var postalCode = splitList[2]?.ToString();
                        var adTitle = splitList[3]?.ToString();
                        var description = splitList[4]?.ToString();
                        var allImages = splitList[5]?.ToString();
                        var price = splitList[6]?.ToString();
                        var phoneNumber = splitList[7]?.ToString();
                        //var allImages = string.Empty;
                        #region AdTitle Validation
                        int adTitleCount = adTitle.Count();

                        if (adTitleCount >= 100)
                        {                            
                            GlobusLogHelper.log.Info(Log.CustomMessage, accountName, SocialNetworks.UK, ActivityType.AdPosts, $"Ad Title Can't be more than 100 Characters..!!");
                            continue;
                        }
                        #endregion

                        #region Validate Description

                        int countSpaces = description.Count(Char.IsWhiteSpace); // 6
                        int countWords = description.Split().Length;
                        if (countWords <= 13)
                        {                            
                            GlobusLogHelper.log.Info(Log.CustomMessage, accountName, SocialNetworks.UK, ActivityType.AdPosts, "Description should be with a minimum of 12 words..!! ");
                            continue;
                        }

                        description = " " + SpinTexHelper.GetSpinText(description) + " ";

                        description = System.Text.RegularExpressions.Regex.Replace(description, "<br>", "\n");

                        #endregion

                        var descriptionForDataGrid = (description.Length > 70 ? $"{description.Substring(0, 70)}..." : description).Replace("\n", "");



                        var createadinfo = new CreateAdPostInfo();
                        createadinfo.AccountName = accountName;
                        createadinfo.Keyword = keyword;
                        createadinfo.PostalCode = postalCode;
                        createadinfo.AdTitle = adTitle;
                        createadinfo.Description = description;
                        createadinfo.ImagePath = allImages;
                        createadinfo.Price = price;
                        createadinfo.PhoneNumber = phoneNumber;
                        AdPostModel.ObsCreateAdPostInfo.Add(createadinfo);
                       // AdPostModel.ListAdInfo.Add(createadinfo);
                    }
                    catch (Exception ex)
                    {
                        ex.DebugLog();
                    }
                  
                }                
                GlobusLogHelper.log.Info("ads details sucessfully uploaded !!");
            }

            //AdCollection.Clear();
            //AdCollection.AddRange(FileUtilities.FileBrowseAndReader().Where(x => !string.IsNullOrEmpty(x.Trim()))
            //    .Select(x => x.Trim()).Distinct());
            //var iterCount = 0;
            //foreach (var adDetails in AdCollection)
            //{
            //    iterCount++;

            //    try
            //    {
            //        var postAds = adDetails.Replace("\t", "<>");
            //        var splitList = postAds.Split(new[] { "<>" }, StringSplitOptions.None).Select(x => x.Trim()).ToList();

            //        var keyword = splitList[1];
            //        var postalCode = splitList[2];
            //        var adTitle = splitList[3];
            //        var description = splitList[5];
            //        var allImages = splitList[4];
            //        var price = splitList[6];
            //        //var phoneNumber = splitList[7];
            //        //var allImages = string.Empty;


            //        #region AdTitle Validation
            //        int adTitleCount = adTitle.Count();

            //        if (adTitleCount >= 100)
            //        {
            //            GlobusLogHelper.log.Info(Log.CustomMessage, "Input Error", $"Ad Title Can't be more than 100 Characters..!!. [ Input No : {iterCount} ]");
            //            continue;
            //        }
            //        #endregion

            //        #region Validate Description

            //        int countSpaces = description.Count(Char.IsWhiteSpace); // 6
            //        int countWords = description.Split().Length;
            //        if (countWords <= 13)
            //        {
            //            GlobusLogHelper.log.Info(Log.CustomMessage, "Input Error", $"Description should be with a minimum of 12 words..!! [ Input No : {iterCount} ]");
            //            continue;
            //        }

            //        description = " " + SpinTexHelper.GetSpinText(description) + " ";

            //        description = System.Text.RegularExpressions.Regex.Replace(description, "<br>", "\n");

            //        #endregion

            //        #region Validate Images
            //        //string[] arrayOfAllImages = System.Text.RegularExpressions.Regex.Split(allImages, ";").ToArray();
            //        //foreach(string singleImage in arrayOfAllImages)
            //        //{
            //        //    if (!File.Exists(singleImage))
            //        //    {
            //        //        splitList[4] = "Invalid Path";
            //        //        GlobusLogHelper.Log.Info(singleImage + "is not a valid path");
            //        //    }
            //        //}

            //        //var imagePathValidation = "";

            //        //if (!File.Exists(imagePathValidation) && imagePathValidation.Contains("."))
            //        //{
            //        //    splitList[4] = "Invalid Path";
            //        //    GlobusLogHelper.Log.Info(imagePathValidation + "is not a valid path");
            //        //}
            //        //else
            //        //{
            //        //    splitList[4] = imagePathValidation;
            //        //}

            //        #endregion

            //        var descriptionForDataGrid = (description.Length > 70 ? $"{description.Substring(0, 70)}..." : description).Replace("\n", "");

            //        ListAdInfo.Add(new CreateAdPostInfo
            //        {
            //            Id = Utilities.GetGuid(),
            //            AccountName = splitList[0],
            //            Keyword = splitList[1],
            //            PostalCode = splitList[2],
            //            AdTitle = splitList[3],
            //            ImagePath = allImages,
            //            Description = description,
            //            DescriptionForDataGridView = descriptionForDataGrid,
            //            Price = splitList[6],
            //            //PhoneNo = splitList[7],
            //        });


            //        AdPostModel.ObsCreateAdPostInfo.Add(new CreateAdPostInfo
            //        {
            //            Id = Utilities.GetGuid(),
            //            AccountName = splitList[0],
            //            Keyword = splitList[1],
            //            PostalCode = splitList[2],
            //            AdTitle = splitList[3],
            //            ImagePath = allImages,
            //            Description = description,
            //            DescriptionForDataGridView = descriptionForDataGrid,
            //            Price = splitList[6],
            //        });

            //    }
            //    catch (Exception ex)
            //    {
            //        ex.DebugLog();
            //        GlobusLogHelper.log.Info(Log.CustomMessage, "Input Error", "Please insert Ads list in proper format");
            //    }
            //}
            ////  GlobusLogHelper.Log.Info($"{ListAds.Count} unique Ad{(ListAds.Count > 1 ? "s" : "")} uploaded");

        }





        private void ExecuteAdPost(object obj)
        {
            //try
            //{
            //    ModuleSettingsUserControl =
            //        obj as ModuleSettingsUserControl<AdPostViewModel, AdPostModel>;
            //    if (AdPostModel.ObsCreateAdPostInfo.Count == 0)
            //        AdPostModel.ObsCreateAdPostInfo = new ObservableCollectionBase<CreateAdPostInfo>();

            //    if (ModuleSettingsUserControl != null)
            //    {
            //        var a=AdPostModel.CreateAdPostInfo.Keyword;
            //        var accountInfo = ModuleSettingsUserControl.ObjViewModel.AdPostModel.CreateAdPostInfo;
            //        accountInfo.Keyword = accountInfo.Keyword.Trim();
            //        accountInfo.PostalCode = accountInfo.PostalCode.Trim();
            //        accountInfo.AdTitle = accountInfo.AdTitle.Trim();
            //        accountInfo.Description = accountInfo.Description.Trim();

            //        if (string.IsNullOrEmpty(accountInfo.Keyword) || string.IsNullOrEmpty(accountInfo.PostalCode) ||
            //            string.IsNullOrEmpty(accountInfo.AdTitle) || string.IsNullOrEmpty(accountInfo.Description))
            //            return;

            //        else if (AdPostModel.LstCreateAdPostInfo.Count > 0 &&
            //                 !string.IsNullOrEmpty(accountInfo.Keyword))
            //            AdPostModel.LstCreateAdPostInfo.ForEach(acc =>
            //            {
            //                if (AdPostModel.ObsCreateAdPostInfo.All(info => info.Keyword != acc.Keyword))
            //                {
            //                    AdPostModel.ObsCreateAdPostInfo.Add(new CreateAdPostInfo
            //                    {
            //                        Keyword=acc.Keyword,
            //                        PostalCode=acc.PostalCode,
            //                        AdTitle=acc.AdTitle,
            //                        Description=acc.Description
            //                    });
            //                }
            //            });

            //        else if (AdPostModel.ObsCreateAdPostInfo.All(info => info.Keyword != accountInfo.Keyword))
            //        {
            //            AdPostModel.ObsCreateAdPostInfo.Add(new CreateAdPostInfo
            //            {
            //                Keyword =accountInfo.Keyword,
            //                PostalCode = accountInfo.PostalCode,
            //                AdTitle = accountInfo.AdTitle,
            //                Description = accountInfo.Description
            //            });
            //        }
            //        else
            //            return;

            //        accountInfo.Keyword = string.Empty;
            //        accountInfo.PostalCode = string.Empty;
            //        accountInfo.AdTitle = string.Empty;
            //        accountInfo.Description = string.Empty;
            //    }

            //    ToasterNotification.ShowSuccess("Account Details Addded Succesfully");
            //}
            //catch
            //{
            //    // ignored
            //}
            //try
            //{
            //    ModuleSettingsUserControl =
            //        obj as ModuleSettingsUserControl<AdPostViewModel, AdPostModel>;
            //    if (AdPostModel.ObsAdPostDetailsModel.Count == 0)
            //        AdPostModel.ObsAdPostDetailsModel = new ObservableCollectionBase<AdPostDetailsModel>();

            //    if (ModuleSettingsUserControl != null)
            //    {
            //        var accountInfo = ModuleSettingsUserControl.ObjViewModel.AdPostModel.AdPostDetailsModel;
            //        accountInfo.Keyword = accountInfo.Keyword.Trim();
            //        accountInfo.PostalCode = accountInfo.PostalCode.Trim();
            //        accountInfo.Description = accountInfo.Description.Trim();
            //        accountInfo.AdTitle = accountInfo.AdTitle.Trim();
            //    }



            //    else if (AdPostModel.LstAdPostDetailsModel.Count > 0 &&
            //             !string.IsNullOrEmpty(AdPostModel.AdPostDetailsModel.Keyword))
            //        AdPostModel.LstAdPostDetailsModel.ForEach(acc =>
            //        {
            //            if (AdPostModel.ObsAdPostDetailsModel.All(info => info.Keyword != acc.Keyword))
            //            {
            //                AdPostModel.ObsAdPostDetailsModel.Add(new AdPostDetailsModel
            //                {
            //                    Keyword=acc.Keyword,
            //                    PostalCode=acc.PostalCode,
            //                    Description=acc.Description,
            //                    AdTitle=acc.AdTitle
            //                });
            //            }
            //        });

            //    else if (AdPostModel.ObsAdPostDetailsModel.All(info => info.Keyword != AdPostModel.AdPostDetailsModel.Keyword))
            //    {
            //        AdPostModel.ObsAdPostDetailsModel.Add(new AdPostDetailsModel
            //        {
            //            Keyword = AdPostModel.AdPostDetailsModel.Keyword,
            //            PostalCode = AdPostModel.AdPostDetailsModel.PostalCode,
            //            Description = AdPostModel.AdPostDetailsModel.Description,
            //            AdTitle = AdPostModel.AdPostDetailsModel.AdTitle
            //        });
            //    }
            //    else
            //        return;

            //    AdPostModel.AdPostDetailsModel.Keyword = string.Empty;
            //    AdPostModel.AdPostDetailsModel.PostalCode = string.Empty;
            //    AdPostModel.AdPostDetailsModel.Description = string.Empty;



            //    ToasterNotification.ShowSuccess("Account Details Addded Succesfully");
            //}
            //catch
            //{
            //    // ignored
            //}
        }
    }
}
