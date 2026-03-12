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

namespace GumtreeAUSUI.Utility.HomeAndGardenScraper
{
   
    public class HomeAndGardenScraperReport : IAusReportFactory
    {
        public static ObservableCollection<HomeAndGardenDetails> InteractedDataModel =
            new ObservableCollection<HomeAndGardenDetails>();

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
                    "Condition,Type,Energy Efficiency,ABN,Accreditation,Services,COVID-19 Safety,Description,Image Url,DateTime";

                InteractedDataModel.ToList().ForEach(report =>
                {
                    try
                    {
                        csvData.Add((report.QueryType ?? " ") + "," + (report.QueryValue ?? " ").Replace(",", " ") + "," + (report.AccountName ?? "").Replace(",", " ") + "," +
                                    (report.Url ?? "").Replace(",", " ") + "," + (report.Title ?? "").Replace(",", " ") + "," +
                                    (report.State ?? "").Replace(",", " ") + "," + (report.City ?? "").Replace(",", " ") + "," +
                                    (report.PhoneNumber ?? "").Replace(",", " ") + "," + (report.AdId ?? "").Replace(",", " ") + "," + (report.Price ?? "").Replace(",", "") + "," +
                                    (report.Date_Listed ?? "").Replace(",", " ") + "," + (report.Last_Edited ?? "").Replace(",", "") + "," +
                                    (report.Brand ?? "").Replace(",", " ") + "," + (report.Condition ?? "").Replace(",", "") + "," +
                                    (report.Type ?? "").Replace(",", " ") + "," + (report.Energy_Efficiency ?? "").Replace(",", "") + "," +
                                    (report.ABN ?? "").Replace(",", " ") + "," + (report.Accreditation ?? "").Replace(",", "") + "," +
                                    (report.Services ?? "").Replace(",", " ") + "," + (report.COVID_19_Safety ?? "").Replace(",", "") + "," +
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
                    "Condition,Type,Energy Efficiency,ABN,Accreditation,Services,COVID-19 Safety,Description,Image Url,DateTime";

                AccountsInteractedUsers.ToList().ForEach(report =>
                {
                    try
                    {
                        csvData.Add((report.QueryType ?? "") + "," + (report.QueryValue ?? "") + "," +
                                     (report.Url ?? "") + "," + (report.Title ?? "") + "," +
                                     (report.State ?? "") + "," + (report.City ?? "") + "," +
                                     (report.PhoneNumber ?? "") + "," + (report.AdId ?? "") + "," +
                                     (report.Price ?? "" + ",") + "," + (report.Date_Listed ?? "") + "," +
                                     (report.Last_Edited ?? "") + "," + (report.HomeandGarden_Brand ?? "") + "," +
                                     (report.Condition ?? "") + "," + (report.HomeandGarden_Type ?? "") + "," +
                                     (report.Energy_Efficiency ?? "") + "," + (report.ABN ?? "") + "," +
                                     (report.Accreditation ?? "") + "," + (report.Services ?? "") + "," +
                                     (report.COVID_19_Safety ?? "") + "," +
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
                    InteractedDataModel.Add(new HomeAndGardenDetails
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
                        Brand = report.HomeandGarden_Brand,
                        Condition=report.Condition,
                        Type=report.HomeandGarden_Type,
                        Energy_Efficiency=report.Energy_Efficiency,
                        ABN=report.ABN,
                        Accreditation=report.Accreditation,
                        Services=report.Services,                        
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
                    new GridViewColumnDescriptor {ColumnHeaderText = "Condition", ColumnBindingText = "Condition"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Type", ColumnBindingText = "Type"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Energy_Efficiency", ColumnBindingText = "Energy_Efficiency"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "ABN", ColumnBindingText = "ABN"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Accreditation", ColumnBindingText = "Accreditation"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Services", ColumnBindingText = "Services"},                   
                    new GridViewColumnDescriptor {ColumnHeaderText = "COVID_19 Safety", ColumnBindingText = "COVID_19_Safety"},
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
                IList reportDetails = dataBase.GetInteractedData(ActivityType.HomeandGardenScraper).ToList();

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
                            HomeandGarden_Brand = report.HomeandGarden_Brand,
                            Condition = report.Condition,
                            HomeandGarden_Type = report.HomeandGarden_Type,
                            Energy_Efficiency = report.Energy_Efficiency,
                            ABN = report.ABN,
                            Accreditation = report.Accreditation,
                            Services = report.Services,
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

