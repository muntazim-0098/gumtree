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
using System.Windows.Data;

namespace GumtreeUKUI.Utility.JobsScraper
{
   
    public class JobsScraperReport : IUkReportFactory
    {
        public static ObservableCollection<JobsScraperDetails> InteractedDataModel =
            new ObservableCollection<JobsScraperDetails>();

        private int _i;

        public ObservableCollection<InteractedData> AccountsInteractedUsers =
            new ObservableCollection<InteractedData>();

        public string Header { get; set; } = string.Empty;

        public void ExportReports(ReportType dataSelectionType, string fileName)
        {
            var csvData = new List<string>();

            var value = dataSelectionType.ToString();
            var reports = (ReportType)Enum.Parse(typeof(ReportType), value);

            #region Campaign reports

            if (reports == ReportType.Campaign)
            {
                Header = "Query Type, Query Value, Account Username, Url,Title,State,City,Post Code,Seller Name,Phone Number,Job Hours,Posted,Language,Job Level," +
                   "Salary,Recruiter,Closes,Contract type,Recruiter type,Description, Date";
                InteractedDataModel.ToList().ForEach(report =>
                {
                    try
                    {
                        csvData.Add((report.QueryType ?? " ") + "," + (report.QueryValue ?? " ").Replace(",", " ") + "," + (report.AccountName ?? "").Replace(",", " ") + "," +
                                  (report.Url ?? "").Replace(",", " ") + "," + (report.Title ?? "").Replace(",", " ") + "," +
                                    (report.State ?? "").Replace(",", " ") + "," + (report.City ?? "").Replace(",", " ") + "," +
                                    (report.postcode ?? "").Replace(",", " ") + "," + (report.SellerName ?? "").Replace(",", " ") + "," + 
                                    (report.PhoneNumber ?? "").Replace(",", " ") + "," + (report.JOb_Hours ?? "").Replace(",", "") + "," +
                                    (report.Posted ?? "" + ",").Replace(",", " ") + "," + (report.Job_Language ?? "").Replace(",", " ") + ","+
                                    (report.Job_Level ?? "").Replace(",", " ") + "," + (report.Salary ?? "").Replace(",", " ") + "," +
                                    (report.Recruiter ?? "").Replace(",", " ") + "," + (report.Closes ?? "").Replace(",", " ") + "," +
                                     (report.Contracttype ?? "").Replace(",", " ") + "," + (report.Recruiter_type ?? "").Replace(",", " ") + "," +
                                    (report.Description ?? "").Replace(",", " ").Replace("\n", " ") + "," + (report.InteractionTime));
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
                Header = "Query Type, Query Value, Account Username, Url,Title,State,City,Post Code,Seller Name,Phone Number,Job Hours,Posted,Language,Job Level," +
                   "Salary,Recruiter,Closes,Contract type,Recruiter type,Description, Date";

                AccountsInteractedUsers.ToList().ForEach(report =>
                {
                    try
                    {
                        csvData.Add((report.QueryType ?? "") + "," + (report.QueryValue ?? "") + "," +
                                     (report.Url ?? "") + "," + (report.Title ?? "") + "," +
                                     (report.State ?? "") + "," + (report.City ?? "") + "," +
                                     (report.Location_PostCode ?? "") + "," + (report.Sellar_Name ?? "") + "," + 
                                     (report.PhoneNumber ?? "") + "," + (report.JOb_Hours ?? "") + "," +
                                     (report.Posted ?? "") + "," + (report.Job_Language ?? "") + "," +
                                     (report.Job_Level ?? "") + "," + (report.Salary ?? "") + "," +
                                     (report.Recruiter ?? "") + "," + (report.Closes ?? "") + "," +
                                     (report.ContractType ?? "") + "," + (report.Recruiter_type ?? "") + "," +
                                     (report.Description ?? "") + "," + (report.InteractionTime));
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

            dataBase.GetAllInteractedData().ForEach(
                report =>
                {
                    InteractedDataModel.Add(new JobsScraperDetails
                    {
                        Id = report.Id,
                        AccountName = report.AccountEmail,                        
                        QueryType = report.QueryType,
                        QueryValue = report.QueryValue,
                        Url = report.Url,
                        Title = report.Title,
                        State = report.State,
                        City = report.City,
                        postcode = report.Location_PostCode,
                        SellerName = report.Sellar_Name,
                        PhoneNumber = report.PhoneNumber,
                        JOb_Hours=report.JOb_Hours, 
                        Posted = report.Posted,    
                        Job_Language=report.Job_Language,
                        Job_Level=report.Job_Level,
                        Salary=report.Salary,
                        Recruiter=report.Recruiter,
                        Closes=report.Closes,
                        Contracttype=report.ContractType,
                        Recruiter_type=report.Recruiter_type,
                        Description = report.Description,
                        InteractionTime = report.InteractionTime.EpochToDateTimeUtc() + forLocalTime,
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
                    new GridViewColumnDescriptor {ColumnHeaderText = "Query Type", ColumnBindingText = "QueryType"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Url", ColumnBindingText = "Url"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Title", ColumnBindingText = "Title"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "State", ColumnBindingText = "State"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "City", ColumnBindingText = "City"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "postcode", ColumnBindingText = "postcode"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "SellerName", ColumnBindingText = "SellerName"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Phone Number", ColumnBindingText = "PhoneNumber"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Job Hours", ColumnBindingText = "JOb_Hours"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Posted", ColumnBindingText = "Posted"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Language", ColumnBindingText = "Job_Language"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Job Level", ColumnBindingText = "Job_Level"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Salary", ColumnBindingText = "Salary"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Recruiter", ColumnBindingText = "Recruiter"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Closes", ColumnBindingText = "Closes"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Contract type", ColumnBindingText = "Contracttype"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Recruiter type", ColumnBindingText = "Recruiter_type"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Description", ColumnBindingText = "Description"},                    
                    new GridViewColumnDescriptor {ColumnHeaderText = "Date Scraped", ColumnBindingText = "InteractionTime"}

                };

            //reportModel.ReportCollection = CollectionViewSource.GetDefaultView(InteractedUsersModel);

            #endregion

            return new ObservableCollection<object>(InteractedDataModel);
        }


        public ObservableCollection<QueryInfo> GetSavedQuery(ActivityType subModuleName, string activitySettings)
        {
            return JsonConvert.DeserializeObject<DataScraperModel>(activitySettings).SavedQueries;
        }

        public IList GetAccountReport(IDbAccountService dataBase)
        {
            try
            {
                IList reportDetails = dataBase.GetInteractedData(ActivityType.PropertyScraper).ToList();

                foreach (InteractedData report in reportDetails)
                {
                    _i = _i + 1;
                    AccountsInteractedUsers.Add(
                        new InteractedData
                        {
                            Id = _i,
                            ActivityType = report.ActivityType,
                            QueryValue = report.QueryValue,
                            QueryType = report.QueryType,
                            InteractionTime = report.InteractionTime,
                            Url = report.Url,
                            Title = report.Title,
                            State = report.State,
                            City = report.City,
                            Location_PostCode = report.Location_PostCode,
                            Sellar_Name = report.Sellar_Name,
                            PhoneNumber = report.PhoneNumber,                           
                            JOb_Hours = report.JOb_Hours,
                            Posted = report.Posted,
                            Job_Language = report.Job_Language,
                            Job_Level = report.Job_Level,
                            Salary = report.Salary,
                            Recruiter = report.Recruiter,
                            Closes = report.Closes,                            
                            ContractType=report.ContractType,
                            Recruiter_type = report.Recruiter_type,
                            Description = report.Description,
                            ImageUrl = report.ImageUrl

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
