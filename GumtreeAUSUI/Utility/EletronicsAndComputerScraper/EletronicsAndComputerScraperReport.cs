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

namespace GumtreeAUSUI.Utility.EletronicsAndComputerScraper
{
    
    public class EletronicsAndComputerScraperReport : IAusReportFactory
    {
        public static ObservableCollection<EletronicsAndComputerScraperDetails> InteractedDataModel =
            new ObservableCollection<EletronicsAndComputerScraperDetails>();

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
                Header = "Query Type, Query Value, Account Username, Url,Title,State,City,Phone Number,Ad Id,Price,Date Listed,Last Edited,Brand," +
                    "RAM Computer Memory,Hard Drive Capacity,Operating System,Storage Capacity,Lock Status,Colour,Condition,COVID-19 Safety,Description,Image Url,DateTime";

                InteractedDataModel.ToList().ForEach(report =>
                {
                    try
                    {
                        csvData.Add((report.QueryType ?? " ") + "," + (report.QueryValue ?? " ").Replace(",", " ") + "," + (report.AccountName ?? "").Replace(",", " ") + "," +
                                    (report.Url ?? "").Replace(",", " ") + "," + (report.Title ?? "").Replace(",", " ") + "," +
                                    (report.State ?? "").Replace(",", " ") + "," + (report.City ?? "").Replace(",", " ") + "," +
                                    (report.PhoneNumber ?? "").Replace(",", " ") + "," + (report.AdId ?? "").Replace(",", " ") + "," + (report.Price ?? "").Replace(",", "") + "," +
                                    (report.Date_Listed ?? "").Replace(",", " ") + "," + (report.Last_Edited ?? "").Replace(",", "") + "," +
                                    (report.Brand ?? "").Replace(",", " ") + "," + (report.RAM_Computer_Memory ?? "").Replace(",", "") + "," +
                                    (report.Hard_Drive_Capacity ?? "").Replace(",", " ") + "," + (report.Operating_System ?? "").Replace(",", "") + "," +
                                    (report.Storage_Capacity ?? "").Replace(",", " ") + "," + (report.Lock_Status ?? "").Replace(",", "") + "," +
                                    (report.Color ?? "").Replace(",", " ") + "," + (report.Condition ?? "").Replace(",", "") + "," +
                                    (report.COVID_19_Safety ?? "").Replace(",", "") + "," +
                                    (report.Description ?? "").Replace(",", " ").Replace("\n", " ") + "," + (report.ImageUrl ?? "").Replace(",", " ") + "," +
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
                Header = "Query Type, Query Value, Account Username, Url,Title,State,City,Phone Number,Ad Id,Price,Date Listed,Last Edited,Brand," +
                    "RAM Computer Memory,Hard Drive Capacity,Operating System,Storage Capacity,Lock Status,Colour,Condition,COVID-19 Safety,Description,Image Url,DateTime";

                AccountsInteractedUsers.ToList().ForEach(report =>
                {
                    try
                    {
                        csvData.Add((report.QueryType ?? "") + "," + (report.QueryValue ?? "") + "," +
                                     (report.Url ?? "") + "," + (report.Title ?? "") + "," +
                                     (report.State ?? "") + "," + (report.City ?? "") + "," +
                                     (report.PhoneNumber ?? "") + "," + (report.AdId ?? "") + "," +
                                     (report.Price ?? "" + ",") + "," + (report.Date_Listed ?? "") + "," +
                                     (report.Last_Edited ?? "") + "," + (report.Brand ?? "") + "," +
                                     (report.RAM_Computer_Memory ?? "") + "," + (report.Hard_Drive_Capacity ?? "") + "," +
                                     (report.Operating_System ?? "") + "," + (report.Storage_Capacity ?? "") + "," +
                                     (report.Lock_Status ?? "") + "," + (report.Color ?? "") + "," +
                                     (report.Condition ?? "") + "," +  (report.COVID_19_Safety ?? "") + "," +
                                     (report.Description ?? "") + "," + (report.ImageUrl ?? "") + "," +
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

            dataBase.GetAllInteractedData().ForEach(
                report =>
                {
                    InteractedDataModel.Add(new EletronicsAndComputerScraperDetails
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
                        Price = report.Price,
                        Date_Listed = report.Date_Listed,
                        Last_Edited = report.Last_Edited,
                        Brand = report.Brand,
                        RAM_Computer_Memory = report.RAM_Computer_Memory,
                        Hard_Drive_Capacity = report.Hard_Drive_Capacity,
                        Operating_System = report.Operating_System,
                        Storage_Capacity = report.Storage_Capacity,
                        Lock_Status = report.Lock_Status,
                        Color = report.Color,
                        Condition = report.Condition,
                        COVID_19_Safety = report.COVID_19_Safety,
                        Description = report.Description,
                        ImageUrl = report.ImageUrl,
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
                    new GridViewColumnDescriptor {ColumnHeaderText = "Price", ColumnBindingText = "Price"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Date Listed", ColumnBindingText = "Date_Listed"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Last Edited", ColumnBindingText = "Last_Edited"},

                    new GridViewColumnDescriptor {ColumnHeaderText = "Brand", ColumnBindingText = "Brand"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "RAM Computer Memory", ColumnBindingText = "RAM_Computer_Memory"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Hard Drive Capacity", ColumnBindingText = "Hard_Drive_Capacity"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Operating System", ColumnBindingText = "Operating_System"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Storage Capacity", ColumnBindingText = "Storage_Capacity"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Lock Status", ColumnBindingText = "Lock_Status"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Color", ColumnBindingText = "Color"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Condition", ColumnBindingText = "Condition"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "COVID 19 Safety", ColumnBindingText = "COVID_19_Safety"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Description", ColumnBindingText = "Description"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Image Url", ColumnBindingText = "ImageUrl"},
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
                IList reportDetails = dataBase.GetInteractedData(ActivityType.EletronicsAndComputerScraper).ToList();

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
                            Price = report.Price,
                            Date_Listed = report.Date_Listed,
                            Last_Edited = report.Last_Edited,
                            Brand = report.Brand,
                            RAM_Computer_Memory = report.RAM_Computer_Memory,
                            Hard_Drive_Capacity = report.Hard_Drive_Capacity,
                            Operating_System = report.Operating_System,
                            Storage_Capacity = report.Storage_Capacity,
                            Lock_Status = report.Lock_Status,
                            Color = report.Color,
                            Condition = report.Condition,
                            COVID_19_Safety = report.COVID_19_Safety,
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
