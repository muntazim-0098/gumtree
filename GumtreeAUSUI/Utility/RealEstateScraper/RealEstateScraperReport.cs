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

namespace GumtreeAUSUI.Utility.RealEstateScraper
{
   
    public class RealEstateScraperReport : IAusReportFactory
    {
        public static ObservableCollection<RealEstateScraperDetails> InteractedDataModel =
            new ObservableCollection<RealEstateScraperDetails>();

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
                Header = "Query Type, Query Value, Account Username, Url,Title,State,City,Phone Number,Ad Id,Price,Date Listed,Last Edited,Business Type," +
                    "For Sale By,Availability,Parking,For Rent By,NumberofBedrooms,NumberofBathrooms,Dwelling Type,Pet Friendly,Furnished,Smoking,Share Basis,Gender Preference,Size (sqm),Description,Image Url,DateTime";

                InteractedDataModel.ToList().ForEach(report =>
                {
                    try
                    {
                        csvData.Add((report.QueryType ?? " ") + "," + (report.QueryValue ?? " ").Replace(",", " ") + "," + (report.AccountName ?? "").Replace(",", " ") + "," +
                                    (report.Url ?? "").Replace(",", " ") + "," + (report.Title ?? "").Replace(",", " ") + "," +
                                    (report.State ?? "").Replace(",", " ") + "," + (report.City ?? "").Replace(",", " ") + "," +
                                    (report.PhoneNumber ?? "").Replace(",", " ") + "," + (report.AdId ?? "").Replace(",", " ") + "," + (report.Price ?? "").Replace(",", "") + "," +
                                    (report.Date_Listed ?? "").Replace(",", " ") + "," + (report.Last_Edited ?? "").Replace(",", "") + "," +
                                    (report.Business_Type ?? "").Replace(",", " ") + "," + (report.For_Sale_By ?? "").Replace(",", "") + "," +
                                    (report.Availability ?? "").Replace(",", " ") + "," + (report.Parking ?? "").Replace(",", "") + "," +
                                    (report.For_Rent_By ?? "").Replace(",", " ") + "," + (report.Number_of_Bedrooms ?? "").Replace(",", "") + "," +
                                    (report.Number_of_Bathrooms ?? "").Replace(",", " ") + "," + (report.Dwelling_Type ?? "").Replace(",", "") + "," +
                                    (report.Pet_Friendly ?? "").Replace(",", " ") + "," + (report.Furnished ?? "").Replace(",", "") + "," +
                                    (report.Smoking ?? "").Replace(",", " ") + "," + (report.Share_Basis ?? "").Replace(",", "") + "," +
                                    (report.Gender_Preference ?? "").Replace(",", " ") + "," + (report.Size_in_squremeter ?? "").Replace(",", "") + "," +                                   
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
                Header = "Query Type, Query Value, Account Username, Url,Title,State,City,Phone Number,Ad Id,Price,Date Listed,Last Edited,Business Type," +
                    "For Sale By,Availability,Parking,For Rent By,NumberofBedrooms,NumberofBathrooms,Dwelling Type,Pet Friendly,Furnished,Smoking,Share Basis,Gender Preference,Size (sqm),Description,Image Url,DateTime";

                AccountsInteractedUsers.ToList().ForEach(report =>
                {
                    try
                    {
                        csvData.Add((report.QueryType ?? "") + "," + (report.QueryValue ?? "") + "," +
                                     (report.Url ?? "") + "," + (report.Title ?? "") + "," +
                                     (report.State ?? "") + "," + (report.City ?? "") + "," +
                                     (report.PhoneNumber ?? "") + "," + (report.AdId ?? "") + "," +
                                     (report.Price ?? "" + ",") + "," + (report.Date_Listed ?? "") + "," +
                                     (report.Last_Edited ?? "") + "," + (report.Business_Type ?? "") + "," +
                                     (report.For_Sale_By ?? "") + "," + (report.Availability ?? "") + "," +
                                     (report.Parking ?? "") + "," + (report.For_Rent_By ?? "") + "," +
                                     (report.Number_of_Bedrooms ?? "") + "," + (report.Number_of_Bathrooms ?? "") + "," +
                                     (report.Dwelling_Type ?? "") + "," + (report.Pet_Friendly ?? "") + "," +
                                     (report.Furnished ?? "") + "," + (report.Smoking ?? "") + "," +
                                     (report.Share_Basis ?? "") + "," + (report.Gender_Preference ?? "") + "," +                                    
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
                    InteractedDataModel.Add(new RealEstateScraperDetails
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
                        Business_Type=report.Business_Type,
                        For_Sale_By=report.For_Sale_By,
                        Availability=report.Availability,
                        Parking=report.Parking,
                        For_Rent_By=report.For_Rent_By,
                        Number_of_Bedrooms=report.Number_of_Bedrooms,
                        Number_of_Bathrooms=report.Number_of_Bathrooms,
                        Dwelling_Type=report.Dwelling_Type,
                        Pet_Friendly=report.Pet_Friendly,
                        Furnished=report.Furnished,
                        Smoking=report.Smoking,
                        Share_Basis=report.Share_Basis,
                        Gender_Preference=report.Gender_Preference,
                        Size_in_squremeter=report.Size_in_squremeter,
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

                    new GridViewColumnDescriptor {ColumnHeaderText = "Business Type", ColumnBindingText = "Business_Type"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "For Sale By", ColumnBindingText = "For_Sale_By"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Availability", ColumnBindingText = "Availability"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Parking", ColumnBindingText = "Parking"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "For Rent By", ColumnBindingText = "For_Rent_By"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Number of Bedrooms", ColumnBindingText = "Number_of_Bedrooms"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Number of Bathrooms", ColumnBindingText = "Number_of_Bathrooms"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Dwelling Type", ColumnBindingText = "Dwelling_Type"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Pet Friendly", ColumnBindingText = "Pet_Friendly"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Furnished", ColumnBindingText = "Furnished"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Smoking", ColumnBindingText = "Smoking"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Share Basis", ColumnBindingText = "Share_Basis"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Gender Preference", ColumnBindingText = "Gender_Preference"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Size in squremeter", ColumnBindingText = "Size_in_squremeter"},                    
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
                IList reportDetails = dataBase.GetInteractedData(ActivityType.RealEstateScraper).ToList();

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
                            Business_Type = report.Business_Type,
                            For_Sale_By = report.For_Sale_By,
                            Availability = report.Availability,
                            Parking = report.Parking,
                            For_Rent_By = report.For_Rent_By,
                            Number_of_Bedrooms = report.Number_of_Bedrooms,
                            Number_of_Bathrooms = report.Number_of_Bathrooms,
                            Dwelling_Type = report.Dwelling_Type,
                            Pet_Friendly = report.Pet_Friendly,
                            Furnished = report.Furnished,
                            Smoking = report.Smoking,
                            Share_Basis = report.Share_Basis,
                            Gender_Preference = report.Gender_Preference,
                            Size_in_squremeter = report.Size_in_squremeter,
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
