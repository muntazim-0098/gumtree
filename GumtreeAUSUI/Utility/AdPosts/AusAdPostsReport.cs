using GumtreeAUSCore.AusLibrary.DAL;
using GumtreeAUSCore.AusModel;
using GumtreeAUSCore.Interface;
using GumtreeAUSUI.Report;
using GumtreeDominatorCore;
using GumtreeDominatorCore.DatabaseHandler.Austables.Account;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Models;
using GumtreeDominatorCore.Utility;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace GumtreeAUSUI.Utility.AdPosts
{
    
    public class AusAdPostsReport : IAusReportFactory
    {
        public static ObservableCollection<AusAdPostDetailsReport> InteractedDataModel =
            new ObservableCollection<AusAdPostDetailsReport>();

        private int _i;

        public ObservableCollection<AusAdPostDataBaseTables> AccountsInteractedUsers =
            new ObservableCollection<AusAdPostDataBaseTables>();

        public string Header { get; set; } = string.Empty;

        public void ExportReports(ReportType dataSelectionType, string fileName)
        {
            var csvData = new List<string>();

            var value = dataSelectionType.ToString();
            var reports = (ReportType)Enum.Parse(typeof(ReportType), value);

            #region Campaign reports

            if (reports == ReportType.Campaign)
            {
                Header = "Account Username,Ad title,Main Category,Sub Category,Tertiary Category,Description,Image Path,Price,Phone number,Location,Ad Id,Posted Url,Date";
                InteractedDataModel.ToList().ForEach(report =>
                {
                    try
                    {
                        csvData.Add((report.AccountName ?? "").Replace(",", " ") + "," +
                                    (report.AdTitle ?? "").Replace(",", " ") + "," + (report.Main_category ?? "").Replace(",", " ") + "," +
                                    (report.Sub_category ?? "").Replace(",", " ") + "," + (report.tertiarycategory ?? "").Replace(",", " ") + "," + (report.Description ?? "").Replace(",", " ") + "," +
                                    (report.ImagePath ?? "").Replace(",", " ") + "," + (report.Price ?? "").Replace(",", "") + "," +
                                    (report.PhoneNumber ?? "" + ",").Replace(",", " ") + "," + (report.Location ?? "" + ",").Replace(",", " ") + "," +
                                   //(report.Website ?? "" + ",").Replace(",", " ") + "," +
                                    (report.AdId ?? "" + ",").Replace(",", " ") + "," +
                                    (report.PostedUrl ?? "" + ",").Replace(",", " ") + "," +
                                    (report.InteractionTime));
                        //csvData.Add(report.QueryType + "," + report.Query + "," + report.AccountName + "," +
                        //            report.ContentId.ToString() + "," + report.Comments + "," + report.Date);
                    }
                    catch (Exception ex)
                    {
                        ex.DebugLog();
                        Console.WriteLine(ex.StackTrace);
                    }
                });
            }

            #endregion

            #region Account reports

            if (reports == ReportType.Account)
            {
                Header = "Account Username,Ad title,Main Category,Sub Category,TertiaryCategory,Description,Image Path,Price,Phone number,Location,Ad Id,Posted Url,Date";

                AccountsInteractedUsers.ToList().ForEach(report =>
                {
                    try
                    {
                        csvData.Add(
                                     (report.AccountEmail ?? "") + "," + (report.AdTitle ?? "") + "," +
                                     (report.Main_category ?? "") + "," + (report.Sub_category ?? "") + "," + (report.TertialryCategory ?? "") + "," +
                                     (report.Description ?? "") + "," + (report.ImagePath ?? "") + "," +
                                     (report.Price ?? "" + ",") + "," + (report.PhoneNumber ?? "") + "," +
                                     (report.Location ?? "" + ",") + "," + 
                                      (report.adId ?? "" + ",") + "," + (report.PostedUrl ?? "") + "," +
                                     (report.InteractionTime));
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.StackTrace);
                    }
                });
            }

            #endregion

            Utilities.ExportReports(fileName, Header, csvData);
        }

        public ObservableCollection<object> GetCampaignsReport(ReportModel reportModel,
            List<KeyValuePair<string, string>> lstQueryDetails, CampaignDetails campaignDetails)
        {
            if (InteractedDataModel.Count >= 0) InteractedDataModel.Clear();
            var forLocalTime = DateTime.Now - DateTime.UtcNow;
            var dataBase = new DbCampaignService(campaignDetails.CampaignId);

            #region get data from InteractedUsers table and add to FollowerReportModel
            
            dataBase.GetAllAdPostsData().ForEach(
                report =>
                {
                    InteractedDataModel.Add(new AusAdPostDetailsReport
                    {
                        Id = report.Id,
                        AccountName = report.AccountEmail,
                        InteractionTime = report.InteractionTime.EpochToDateTimeUtc() + forLocalTime,
                        AdTitle = report.AdTitle,
                        Main_category = report.Main_category,
                        Sub_category = report.Sub_category,    
                        tertiarycategory=report.TertialryCategory,
                        Description = report.Description,
                        ImagePath = report.ImagePath,
                        Price = report.Price,
                        PhoneNumber = report.PhoneNumber,
                        Location=report.Location,
                        Website=report.website,
                        AdId = report.adId,
                        PostedUrl = report.PostedUrl,


                    });
                });

            reportModel.ReportCollection = CollectionViewSource.GetDefaultView(InteractedDataModel);

            #endregion

            #region Generate Reports column with data

            reportModel.GridViewColumn =
                new ObservableCollection<GridViewColumnDescriptor>
                {
                    new GridViewColumnDescriptor {ColumnHeaderText = "ID", ColumnBindingText = "Id"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Account", ColumnBindingText = "AccountName"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Ad Title", ColumnBindingText = "AdTitle"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Main Category", ColumnBindingText = "Main_category"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Sub Category", ColumnBindingText = "Sub_category"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Tertiary Category", ColumnBindingText = "tertiarycategory"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Description", ColumnBindingText = "Description"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "ImagePath", ColumnBindingText = "ImagePath"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Price", ColumnBindingText = "Price"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "PhoneNumber", ColumnBindingText = "PhoneNumber"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Location", ColumnBindingText = "Location"},
                    //new GridViewColumnDescriptor {ColumnHeaderText = "Website", ColumnBindingText = "Website"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Ad Id", ColumnBindingText = "AdId"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Posted Url", ColumnBindingText = "PostedUrl"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Date Scraped", ColumnBindingText = "InteractionTime"}

                };

            //reportModel.ReportCollection = CollectionViewSource.GetDefaultView(InteractedUsersModel);

            #endregion

            return new ObservableCollection<object>(InteractedDataModel);
        }


        public ObservableCollection<QueryInfo> GetSavedQuery(ActivityType subModuleName, string activitySettings)
        {
            return JsonConvert.DeserializeObject<AusAdPostsModel>(activitySettings).SavedQueries;
        }

        public IList GetAccountReport(IDbAccountService dataBase)
        {
            try
            {
                IList reportDetails = dataBase.GetInteractedData(ActivityType.AdPosts).ToList();

                foreach (AusAdPostDataBaseTables report in reportDetails)
                {
                    _i = _i + 1;
                    AccountsInteractedUsers.Add(
                        new AusAdPostDataBaseTables
                        {
                            Id = _i,
                            ActivityType = report.ActivityType,
                            InteractionTime = report.InteractionTime,
                            AdTitle = report.AdTitle,
                            Main_category = report.Main_category,
                            Sub_category = report.Sub_category,
                            TertialryCategory=report.TertialryCategory,
                            Description = report.Description,
                            ImagePath = report.ImagePath,
                            Price = report.Price,
                            PhoneNumber = report.PhoneNumber,
                            Location = report.Location,
                            website = report.website,
                            adId = report.adId,
                            PostedUrl = report.PostedUrl,

                        });
                }
            }
            catch (Exception)
            {
                // ignored
            }

            return AccountsInteractedUsers;
        }
    }
}
