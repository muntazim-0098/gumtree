using GumtreeAUSCore.AusLibrary.DAL;
using GumtreeAUSCore.AusModel;
using GumtreeAUSCore.Interface;
using GumtreeDominatorCore;
using GumtreeDominatorCore.Command;
using GumtreeDominatorCore.Diagnostics.Helpers;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.LogHelper;
using GumtreeDominatorCore.Models;
using GumtreeDominatorCore.Models.AusModel;
using GumtreeDominatorCore.Utility;
using GumtreeDominatorUIUtility.CustomControls;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace GumtreeAUSCore.AusViewModel.AdPost
{
    public interface IAusAdPostsViewModel
    {
        List<string> AdCollection { get; set; }
        ICommand AddAusAdsCommand { get; set; }
        AusAdPostsModel AusAdPostsModel { get; set; }
        ICommand DeleteMultipleAdCommand { get; set; }
        ICommand ImportAusadCommand { get; set; }
        ObservableCollection<AusCreateAdPostInfo> ListAdInfo { get; set; }
        ICommand LoadAllCategoryCommand { get; set; }
        ObservableCollection<TreeCategory> lstCategory { get; set; }
        AusAdPostsModel Model { get; }
        List<CategoryModel> PrimaryCategory { get; set; }
        List<SecondaryCategoryModel> SecondaryCategory { get; set; }
        List<TertiaryCategoryModel> TertiaryCategory { get; set; }
    }
    public class AusAdPostsViewModel : BindableBase, IAusAdPostsViewModel
    {

        private AusAdPostsModel _AusAdPostsModel = new AusAdPostsModel();

        public AusAdPostsModel AusAdPostsModel
        {
            get { return _AusAdPostsModel; }
            set { SetProperty(ref _AusAdPostsModel, value); }
        }

        private ObservableCollection<AusCreateAdPostInfo> _ListAdinfo = new ObservableCollection<AusCreateAdPostInfo>();

        public ObservableCollection<AusCreateAdPostInfo> ListAdInfo
        {
            get { return _ListAdinfo; }
            set { SetProperty(ref _ListAdinfo, value); }
        }

        private ObservableCollection<TreeCategory> _lstCategory = new ObservableCollection<TreeCategory>();

        public ObservableCollection<TreeCategory> lstCategory
        {
            get { return _lstCategory; }
            set { SetProperty(ref _lstCategory, value); }
        }


        public List<string> AdCollection { get; set; } = new List<string>();

        public AusAdPostsModel Model => AusAdPostsModel;


        public ICommand AddAusAdsCommand { get; set; }
        public ICommand LoadAllCategoryCommand { get; set; }
        public ICommand ImportAusadCommand { get; set; }
        public ICommand DeleteMultipleAdCommand { get; set; }

        private List<CategoryModel> _categorymodel = new List<CategoryModel>();

        public List<CategoryModel> PrimaryCategory
        {
            get { return _categorymodel; }
            set { SetProperty(ref _categorymodel, value); }
        }
        private List<SecondaryCategoryModel> _Secondarycategorymodel = new List<SecondaryCategoryModel>();

        public List<SecondaryCategoryModel> SecondaryCategory
        {
            get { return _Secondarycategorymodel; }
            set { SetProperty(ref _Secondarycategorymodel, value); }
        }
        private List<TertiaryCategoryModel> _tertiaryCategoryModel = new List<TertiaryCategoryModel>();

        public List<TertiaryCategoryModel> TertiaryCategory
        {
            get { return _tertiaryCategoryModel; }
            set { SetProperty(ref _tertiaryCategoryModel, value); }
        }
        private ModuleSettingsUserControl<AusAdPostsViewModel, AusAdPostsModel> ModuleSettingsUserControl { get; set; }

        public AusAdPostsViewModel()
        {
            AusAdPostsModel.JobConfiguration = new JobConfiguration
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

            AddAusAdsCommand = new BaseCommand<object>(sender => true, ExecuteAdPost);
            ImportAusadCommand = new BaseCommand<object>(sender => true, ExecuteImportFromCsv);
            LoadAllCategoryCommand = new BaseCommand<object>(sender => true, ExecuteLoadCategory);
            PrimaryCategory = new List<CategoryModel>();
            SecondaryCategory = new List<SecondaryCategoryModel>();
            TertiaryCategory = new List<TertiaryCategoryModel>();
            lstCategory = new ObservableCollection<TreeCategory>();


        }
        /// <summary>
        /// This method is use to load all category
        /// </summary>
        /// <param name="obj"></param>
        private void ExecuteLoadCategory(object obj)
        {
            lstCategory.Clear();
            PrimaryCategory.Clear();
            SecondaryCategory.Clear();
            TertiaryCategory.Clear();
            List<SecondaryCategoryModel> tempsecondarycategory = new List<SecondaryCategoryModel>();
            List<TertiaryCategoryModel> temptertiarycategory = new List<TertiaryCategoryModel>();

            TreeCategory First = new TreeCategory("Cars & Vehicles");
            lstCategory.Add(First);
            int id = 1;
            int count = 0;

            SelectPrimaryCategory();
            SelectSecondaryCategory();
            SelectTertiaryCategory();
            tempsecondarycategory = SecondaryCategory.Where(x => SecondaryCategory
           .All(y => y.PrimaryCategoryId == id)).ToList();
            //SecondaryCategory = SecondaryCategory.Where(x => x.Categoryid == 1).SingleOrDefault()?.CategoryName.ToList();
            //SecondaryCategory = SecondaryCategory.Select(x => x.CategoryName);
            foreach (var prmycategory in tempsecondarycategory)
            {
                try
                {
                    string seccategoryname = prmycategory.CategoryName;
                    TreeCategory CatSecondaryNameTree = new TreeCategory(seccategoryname);
                    First.Children.Add(CatSecondaryNameTree);

                    int getsecondarycategoryid = prmycategory.Categoryid;

                    //int getsecondarycategoryid = SecondaryCategory.FirstOrDefault(x => x.CategoryName == seccategoryname)?.Categoryid ?? 0;
                    temptertiarycategory = TertiaryCategory.Where(x => TertiaryCategory
                          .All(y => y.SecondaryCategoryId == getsecondarycategoryid)).ToList();

                    foreach (var tercategory in temptertiarycategory)
                    {
                        try
                        {
                            string tertiaryCatName = tercategory.CategoryName;
                            TreeCategory CatTertiaryNameTree = new TreeCategory(tertiaryCatName);
                            CatSecondaryNameTree.Children.Add(CatTertiaryNameTree);
                        }
                        catch (Exception)
                        {

                        }
                    }
                }
                catch (Exception)
                {
                }


            }

            foreach (var primarycategory in PrimaryCategory)
            {
                count++;
                if (count > 1)
                {
                    string primaryCatName = primarycategory.CategoryName;
                    TreeCategory CatFirstNameTree = new TreeCategory(primaryCatName);
                    lstCategory.Add(CatFirstNameTree);

                    id = primarycategory.Categoryid;
                    tempsecondarycategory = SecondaryCategory.Where(x => SecondaryCategory
                                                     .All(y => y.PrimaryCategoryId == id)).ToList();

                    foreach (var seccategory in tempsecondarycategory)
                    {
                        try
                        {
                            string secondaryCatName = seccategory.CategoryName;
                            TreeCategory CatSecondaryNameTree = new TreeCategory(secondaryCatName);
                            CatFirstNameTree.Children.Add(CatSecondaryNameTree);

                            id = seccategory.Categoryid;
                            temptertiarycategory = TertiaryCategory.Where(x => TertiaryCategory
                      .All(y => y.SecondaryCategoryId == id)).ToList();

                            foreach (var tercategory in temptertiarycategory)
                            {
                                try
                                {
                                    string tertiaryCatName = tercategory.CategoryName;
                                    TreeCategory CatTertiaryNameTree = new TreeCategory(tertiaryCatName);

                                    CatSecondaryNameTree.Children.Add(CatTertiaryNameTree);
                                }
                                catch (Exception)
                                {
                                }
                            }
                        }
                        catch (Exception)
                        {
                        }
                    }
                }
            }
            First.Initialize();


        }

        private void SelectTertiaryCategory()
        {
            var text = string.Empty;
            using (var stream = Assembly.GetEntryAssembly()
                .GetManifestResourceStream("GumtreeDominator.Categories.TertiaryCategory.txt"))
            {
                TextReader tr = new StreamReader(stream);
                text = tr.ReadToEnd();
            }
            var tertiaryCategoryresults = Regex.Split(text, "\r\n").ToList();
            foreach (var res in tertiaryCategoryresults)
            {
                var finalres = Regex.Split(res, ":").ToList();
                TertiaryCategoryModel tertiarymodel = new TertiaryCategoryModel();
                tertiarymodel.Categoryid = int.Parse(finalres[0]);
                tertiarymodel.CategoryName = finalres[1];
                tertiarymodel.CategoryCode = finalres[2];
                tertiarymodel.SecondaryCategoryId = int.Parse(finalres[3]);
                TertiaryCategory.Add(tertiarymodel);
            }
        }

        private void SelectSecondaryCategory()
        {
            var text = string.Empty;
            using (var stream = Assembly.GetEntryAssembly()
                .GetManifestResourceStream("GumtreeDominator.Categories.SecondaryCategory.txt"))
            {
                TextReader tr = new StreamReader(stream);
                text = tr.ReadToEnd();
            }
            var SecondaryCategoryresults = Regex.Split(text, "\r\n").ToList();
            foreach (var res in SecondaryCategoryresults)
            {
                var finalres = Regex.Split(res, ":").ToList();
                SecondaryCategoryModel secondarymodel = new SecondaryCategoryModel();
                secondarymodel.Categoryid = int.Parse(finalres[0]);
                secondarymodel.CategoryName = finalres[1];
                secondarymodel.CategoryCode = finalres[2];
                secondarymodel.PrimaryCategoryId = int.Parse(finalres[3]);
                SecondaryCategory.Add(secondarymodel);
            }
        }

        private void SelectPrimaryCategory()
        {
            var text = string.Empty;
            using (var stream = Assembly.GetEntryAssembly()
                .GetManifestResourceStream("GumtreeDominator.Categories.PrimaryCategory.txt"))
            {
                TextReader tr = new StreamReader(stream);
                text = tr.ReadToEnd();
            }
            var PrimaryCategoryresults = Regex.Split(text, "\r\n").ToList();
            foreach (var res in PrimaryCategoryresults)
            {
                var finalres = Regex.Split(res, ":").ToList();
                CategoryModel model = new CategoryModel();
                model.Categoryid = int.Parse(finalres[0]);
                model.CategoryName = finalres[1];
                model.CategoryCode = finalres[2];
                PrimaryCategory.Add(model);
            }
        }

        private void ExecuteImportFromCsv(object obj)
        {
            AusAdPostsModel.ObsAusCreateAdPostInfo.Clear();
            AusAdPostsModel.ListAdInfo.Clear();
            AusAdPostsModel.LstImportAccount.Clear();
            AusAdPostsModel.LstImportAccount.AddRange(FileUtilities.FileBrowseAndReader());
            if (AusAdPostsModel.LstImportAccount.Count != 0)
            {

                foreach (var adDetails in AusAdPostsModel.LstImportAccount)
                {
                    try
                    {
                        var postAds = adDetails.Replace("\t", "<>");
                        if (postAds.Contains("Account Name") && postAds.Contains("AdTitle"))
                            continue;
                        var splitList = postAds.Split(new[] { "<>" }, StringSplitOptions.None).Select(x => x.Trim()).ToList();

                        var accountName = splitList[0];
                        var adTitle = splitList[1];
                        var maincategory = splitList[2];
                        var subcategory = splitList[3];
                        var description = splitList[4];
                        var allImages = splitList[5];
                        var price = splitList[6];
                        var phonenumber = splitList[7];
                        var location = splitList[8];
                        //var website = splitList[9];

                        if (maincategory.Count() < 8)
                        {
                            GlobusLogHelper.log.Info(Log.CustomMessage, accountName, SocialNetworks.AUS, ActivityType.AdPosts, $"Main Category Must be more than 8 Characters..!!");
                            continue;
                        }
                        if (adTitle.Count() < 8)
                        {
                            GlobusLogHelper.log.Info(Log.CustomMessage, accountName, SocialNetworks.AUS, ActivityType.AdPosts, $"Ad Title Must be more than 8 Characters..!!");
                            continue;
                        }

                        if (description.Count() < 20 && description.Count() < 4000)
                        {
                            GlobusLogHelper.log.Info(Log.CustomMessage, accountName, SocialNetworks.AUS, ActivityType.AdPosts, "Description Must between 20 to 4000 characters!");
                            continue;
                        }
                        if (phonenumber.Count() > 9)
                        {
                            GlobusLogHelper.log.Info(Log.CustomMessage, accountName, SocialNetworks.AUS, ActivityType.AdPosts, "Please enter a valid phone number. The number you have entered is too long.");
                            continue;
                        }
                        //var descriptionForDataGrid = (description.Length > 70 ? $"{description.Substring(0, 70)}..." : description).Replace("\n", "");

                        var createadinfo = new AusCreateAdPostInfo();
                        createadinfo.AccountName = accountName;
                        createadinfo.AdTitle = adTitle;
                        createadinfo.Primarycategory = maincategory;
                        createadinfo.Secondarycategory = subcategory;
                        createadinfo.Description = description;
                        createadinfo.ImagePath = allImages;
                        createadinfo.Price = price;
                        createadinfo.PhoneNumber = phonenumber;
                        createadinfo.Location = location;
                        //createadinfo.Website = website;
                        AusAdPostsModel.ObsAusCreateAdPostInfo.Add(createadinfo);
                        // AusAdPostsModel.ListAdInfo.Add(createadinfo);
                    }
                    catch (Exception)
                    {
                    }

                }
                GlobusLogHelper.log.Info("ads details sucessfully uploaded !!");
            }



        }
        private void ExecuteAdPost(object obj)
        {
            ModuleSettingsUserControl = obj as ModuleSettingsUserControl<AusAdPostsViewModel, AusAdPostsModel>;
            var adsdetails = ModuleSettingsUserControl.ObjViewModel.AusAdPostsModel.AusCreateAdPostInfo;
            string pricategory = string.Empty;
            string seccategory = string.Empty;
            string tercategory = string.Empty;
            string pricategorycode = string.Empty;
            string seccategorycode = string.Empty;
            string tercategorycode = string.Empty;

            //this method is use to assign all category value whose tertiary category is checked
            SelectCheckedCategory(out pricategory, out seccategory, out tercategory);


            //this method is use to assign category code(html class id) for selected category
            SelectCheckedCategoryCode(out pricategorycode, out seccategorycode, out tercategorycode,
                pricategory, seccategory, tercategory);
            if (string.IsNullOrEmpty(pricategory) || string.IsNullOrEmpty(seccategory) || string.IsNullOrEmpty(tercategory))
            {
                GlobusLogHelper.log.Info(Log.CustomMessage, "", SocialNetworks.AUS, ActivityType.AdPosts, $"Please Select Atleast one category");
                return;
            }
            if (adsdetails.AdTitle.Count() < 8)
            {
                GlobusLogHelper.log.Info(Log.CustomMessage, "", SocialNetworks.AUS, ActivityType.AdPosts, $"Ad Title Must be more than 8 Characters..!!");
                return;
            }

            if (adsdetails.Description.Count() < 20 && adsdetails.Description.Count() < 4000)
            {
                GlobusLogHelper.log.Info(Log.CustomMessage, "", SocialNetworks.AUS, ActivityType.AdPosts, "Description Must between 20 to 4000 characters!");
                return;
            }
            if (adsdetails.PhoneNumber.Count() > 9)
            {
                GlobusLogHelper.log.Info(Log.CustomMessage, "", SocialNetworks.AUS, ActivityType.AdPosts, "Please enter a valid phone number. The number you have entered is too long.");
                return;
            }
            AusAdPostsModel.ObsAusCreateAdPostInfo.Add(new AusCreateAdPostInfo
            {
                AdTitle = adsdetails.AdTitle,
                Description = adsdetails.Description,
                Price = adsdetails.Price,
                Location = adsdetails.Location,
                PhoneNumber = adsdetails.PhoneNumber,
                ImagePath = adsdetails.ImagePath,
                ForSaleOrBuy = adsdetails.ForSale == true ? "ForSale" : "ToBuy",
                Primarycategory = pricategory,
                Secondarycategory = seccategory,
                Tertiarycategory = tercategory,
                PrimarycategoryCode = pricategorycode,
                SecondarycategoryCode = seccategorycode,
                TertiarycategoryCode = tercategorycode

            });
            adsdetails.AdTitle = string.Empty;
            adsdetails.Description = string.Empty;
            adsdetails.Price = string.Empty;
            adsdetails.Location = string.Empty;
            adsdetails.PhoneNumber = string.Empty;
            adsdetails.ImagePath = string.Empty;

        }

        private void SelectCheckedCategoryCode(out string pricategorycode, out string seccategorycode, out string tercategorycode,
                          string pricategory, string seccategory, string tercategory)
        {
            pricategorycode = seccategorycode = tercategorycode = null;
            foreach (var primarycategorycode in PrimaryCategory)
            {
                if (primarycategorycode.CategoryName.Equals(pricategory))
                {
                    pricategorycode = primarycategorycode.CategoryCode;
                    break;
                }
            }
            foreach (var secondarycategorycode in SecondaryCategory)
            {
                if (secondarycategorycode.CategoryName.Equals(seccategory))
                {
                    seccategorycode = secondarycategorycode.CategoryCode;
                    break;
                }
            }
            foreach (var tertiarycategorycode in TertiaryCategory)
            {
                if (tertiarycategorycode.CategoryName.Equals(tercategory))
                {
                    tercategorycode = tertiarycategorycode.CategoryCode;
                    break;
                }
            }
        }

        private void SelectCheckedCategory(out string pricategory, out string seccategory, out string tercategory)
        {
            pricategory = seccategory = tercategory = null;

            foreach (var selectedcategory in lstCategory)
            {
                pricategory = selectedcategory.Name;
                var firstchildren = selectedcategory.Children;
                foreach (var childitem in firstchildren)
                {
                    seccategory = childitem.Name;
                    var secondchildren = childitem.Children;
                    foreach (var lastchild in secondchildren)
                    {
                        if (lastchild.IsChecked == true)
                        {
                            tercategory = lastchild.Name;
                            //lastchild.IsChecked = false;
                            break;
                        }
                    }
                    break;
                }
                break;
            }
        }


    }
}
