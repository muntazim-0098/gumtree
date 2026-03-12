using GumtreeDominatorCore;
using GumtreeDominatorCore.DatabaseHandler.UKtables.Account;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Models;
using GumtreeDominatorCore.Utility;
using GumtreeUKCore.Interface;
using GumtreeUKCore.UKLibrary.DAL;
using GumtreeUKCore.UKModel;
using GumtreeUKUI.Report;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace GumtreeUKUI.Utility.AdPosts
{

    public class AdPostsReport : IUkReportFactory
    {
        public static ObservableCollection<AdPostDetailsReport> InteractedDataModel =
            new ObservableCollection<AdPostDetailsReport>();

        private int _i;

        public ObservableCollection<AdPostData> AccountsInteractedUsers =
            new ObservableCollection<AdPostData>();

        public string Header { get; set; } = string.Empty;

        public void ExportReports(ReportType dataSelectionType, string fileName)
        {
            var csvData = new List<string>();

            var value = dataSelectionType.ToString();
            var reports = (ReportType)Enum.Parse(typeof(ReportType), value);

            #region Campaign reports

            if (reports == ReportType.Campaign)
            {
                Header = "Account Username,Category,Postal Code,Ad title,Description,Image Path,Price,Phone number,Ad Id,Posted Url,Date";
                InteractedDataModel.ToList().ForEach(report =>
                {
                    try
                    {
                        csvData.Add((report.AccountName ?? "").Replace(",", " ") + "," +
                                    (report.Keyword ?? "").Replace(",", " ") + "," + (report.PostalCode ?? "").Replace(",", " ") + "," +
                                    (report.AdTitle ?? "").AsCsvData() + "," + (report.Description ?? "").AsCsvData() + "," +
                                    (report.ImagePath ?? "").AsCsvData() + "," + (report.Price ?? "").Replace(",", "") + "," +
                                    (report.PhoneNumber ?? "" + ",").Replace(",", " ") + "," + (report.AdId ?? "" + ",").Replace(",", " ") + "," +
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
                Header = "Account Username,Category,Postal Code,Ad title,Description,Image Path,Price,Phone number,Ad Id,Posted Url,Date";

                AccountsInteractedUsers.ToList().ForEach(report =>
                {
                    try
                    {
                        csvData.Add(
                                     (report.AccountEmail ?? "") + "," + (report.Keyword ?? "") + "," +
                                     (report.PostalCode ?? "") + "," + (report.AdTitle ?? "").AsCsvData() + "," +
                                     (report.Description ?? "").AsCsvData() + "," + (report.ImagePath ?? "").AsCsvData() + "," +
                                     (report.Price ?? "" + ",") + "," + (report.PhoneNumber ?? "") + "," +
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
                    InteractedDataModel.Add(new AdPostDetailsReport
                    {
                        Id = report.Id,
                        AccountName = report.AccountEmail,
                        InteractionTime = report.InteractionTime.EpochToDateTimeUtc() + forLocalTime,                       
                        Keyword = report.Keyword,
                        PostalCode = report.PostalCode,
                        AdTitle = report.AdTitle,
                        Description = report.Description,
                        ImagePath = report.ImagePath,
                        Price = report.Price,
                        PhoneNumber = report.PhoneNumber,
                        AdId=report.adId,
                        PostedUrl=report.PostedUrl,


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
                    new GridViewColumnDescriptor {ColumnHeaderText = "Category", ColumnBindingText = "Keyword"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Postal Code", ColumnBindingText = "PostalCode"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Ad Title", ColumnBindingText = "AdTitle"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Description", ColumnBindingText = "Description"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "ImagePath", ColumnBindingText = "ImagePath"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Price", ColumnBindingText = "Price"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "PhoneNumber", ColumnBindingText = "PhoneNumber"},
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
            return JsonConvert.DeserializeObject<AdPostModel>(activitySettings).SavedQueries;
        }

        public IList GetAccountReport(IDbAccountService dataBase)
        {
            try
            {
                IList reportDetails = dataBase.GetInteractedData(ActivityType.AdPosts).ToList();

                foreach (AdPostData report in reportDetails)
                {
                    _i = _i + 1;
                    AccountsInteractedUsers.Add(
                        new AdPostData
                        {
                            Id = _i,
                            ActivityType = report.ActivityType,                           
                            InteractionTime = report.InteractionTime,
                            Keyword = report.Keyword,
                            PostalCode = report.PostalCode,
                            AdTitle = report.AdTitle,
                            Description = report.Description,
                            ImagePath = report.ImagePath,
                            Price = report.Price,
                            PhoneNumber = report.PhoneNumber,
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
