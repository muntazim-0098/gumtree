using GumtreeAUSCore.AusLibrary.DAL;
using GumtreeAUSCore.AusModel;
using GumtreeAUSCore.Interface;
using GumtreeAUSUI.Report;
using GumtreeDominatorCore;
using GumtreeDominatorCore.DatabaseHandler.Austables.Account;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Models;
using GumtreeDominatorCore.Utility;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Data;
using Newtonsoft.Json;

namespace GumtreeAUSUI.Utility.JobsScraper
{
   
    public class JobsScraperReport : IAusReportFactory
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
                Header = "Query Type, Query Value, Account Username, Url,Title,State,City,Phone Number,Ad Id,Date Listed,Last Edited,Salary Type," +
                    "Job Type,Advertised By,Salary Detail,Description,DateTime";

                InteractedDataModel.ToList().ForEach(report =>
                {
                    try
                    {
                        csvData.Add((report.QueryType ?? " ") + "," + (report.QueryValue ?? " ").Replace(",", " ") + "," + (report.AccountName ?? "").Replace(",", " ") + "," +
                                    (report.Url ?? "").Replace(",", " ") + "," + (report.Title ?? "").Replace(",", " ") + "," +
                                    (report.State ?? "").Replace(",", " ") + "," + (report.City ?? "").Replace(",", " ") + "," +
                                    (report.PhoneNumber ?? "").Replace(",", " ") + "," + (report.AdId ?? "").Replace(",", " ") + "," + 
                                    (report.Date_Listed ?? "").Replace(",", " ") + "," + (report.Last_Edited ?? "").Replace(",", "") + "," +
                                    (report.Salary_Type ?? "").Replace(",", " ") + "," + (report.Job_Type ?? "").Replace(",", "") + "," +
                                    (report.Advertised_By ?? "").Replace(",", " ") + "," + (report.Salary_Detail ?? "").Replace(",", "") + "," +                                   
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
                Header = "Query Type, Query Value, Account Username, Url,Title,State,City,Phone Number,Ad Id,Date Listed,Last Edited,Salary Type," +
                    "Job Type,Advertised By,Salary Detail,Description,DateTime";

                AccountsInteractedUsers.ToList().ForEach(report =>
                {
                    try
                    {
                        csvData.Add((report.QueryType ?? "") + "," + (report.QueryValue ?? "") + "," +
                                     (report.Url ?? "") + "," + (report.Title ?? "") + "," +
                                     (report.State ?? "") + "," + (report.City ?? "") + "," +
                                     (report.PhoneNumber ?? "") + "," + (report.AdId ?? "") + "," +
                                    (report.Date_Listed ?? "") + "," + (report.Last_Edited ?? "") + "," +
                                    (report.Salary_Type ?? "") + "," +(report.Job_Type ?? "") + "," +
                                    (report.Advertised_By ?? "") + "," +(report.Salary_Detail ?? "") + "," + 
                                     (report.Description ?? "") + "," +   (report.InteractionTime));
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
                        PhoneNumber = report.PhoneNumber,
                        AdId = report.AdId,                      
                        Date_Listed = report.Date_Listed,
                        Last_Edited = report.Last_Edited,
                        Salary_Type = report.Salary_Type,
                        Job_Type=report.Job_Type,
                        Advertised_By=report.Advertised_By,
                        Salary_Detail=report.Salary_Detail,
                        Description = report.Description,                       
                        InteractionTime = report.InteractionTime.EpochToDateTimeUtc() + forLocalTime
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
                    new GridViewColumnDescriptor {ColumnHeaderText = "Phone Number", ColumnBindingText = "PhoneNumber"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Ad Id", ColumnBindingText = "AdId"},                   
                    new GridViewColumnDescriptor {ColumnHeaderText = "Date Listed", ColumnBindingText = "Date_Listed"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Last Edited", ColumnBindingText = "Last_Edited"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Salary Type", ColumnBindingText = "Salary_Type"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Job Type", ColumnBindingText = "Job_Type"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Advertised By", ColumnBindingText = "Advertised_By"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Salary Detail", ColumnBindingText = "Salary_Detail"},
                    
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
                IList reportDetails = dataBase.GetInteractedData(ActivityType.JobsScraper).ToList();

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
                            Url = report.Url,
                            Title = report.Title,
                            State = report.State,
                            City = report.City,
                            PhoneNumber = report.PhoneNumber,
                            AdId = report.AdId,
                            Date_Listed = report.Date_Listed,
                            Last_Edited = report.Last_Edited,
                            Salary_Type = report.Salary_Type,
                            Job_Type = report.Job_Type,
                            Advertised_By = report.Advertised_By,
                            Salary_Detail = report.Salary_Detail,
                            Description = report.Description,
                            ImageUrl = report.ImageUrl,
                            InteractionTime = report.InteractionTime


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
