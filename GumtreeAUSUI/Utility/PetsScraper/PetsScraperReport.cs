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

namespace GumtreeAUSUI.Utility.PetsScraper
{
    public class PetsScraperReport : IAusReportFactory
    {
        public static ObservableCollection<PetsScraperDetails> InteractedDataModel =
            new ObservableCollection<PetsScraperDetails>();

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
                Header = "Query Type, Query Value, Account Username, Url,Title,State,City,Phone Number,Ad Id,Price,Date Listed,Last Edited,The state where this ad will be found," +
                    "Breed,Size,Pet's Date of Birth,Purebred,Pet Offered By,Microchip no,Pet Age,Rehome From,Condition,Breeder Licence no,Exchange Source no,Description,Image Url,DateTime";

                InteractedDataModel.ToList().ForEach(report =>
                {
                    try
                    {
                        csvData.Add((report.QueryType ?? " ") + "," + (report.QueryValue ?? " ").Replace(",", " ") + "," + (report.AccountName ?? "").Replace(",", " ") + "," +
                                    (report.Url ?? "").Replace(",", " ") + "," + (report.Title ?? "").Replace(",", " ") + "," +
                                    (report.State ?? "").Replace(",", " ") + "," + (report.City ?? "").Replace(",", " ") + "," +
                                    (report.PhoneNumber ?? "").Replace(",", " ") + "," + (report.AdId ?? "").Replace(",", " ") + "," + (report.Price ?? "").Replace(",", "") + "," +
                                    (report.Date_Listed ?? "").Replace(",", " ") + "," + (report.Last_Edited ?? "").Replace(",", "") + "," +
                                    (report.The_state_where_this_ad_will_be_found ?? "").Replace(",", " ") + "," + (report.Breed ?? "").Replace(",", "") + "," +
                                    (report.Size ?? "").Replace(",", " ") + "," + (report.Pets_Date_of_Birth ?? "").Replace(",", "") + "," +
                                    (report.Purebred ?? "").Replace(",", " ") + "," + (report.Pet_Offered_By ?? "").Replace(",", "") + "," +
                                    (report.Microchip_no ?? "").Replace(",", " ") + "," + (report.Pet_Age ?? "").Replace(",", " ") + "," +
                                    (report.Rehome_From ?? "").Replace(",", " ") + "," + (report.Condition ?? "").Replace(",", " ") + "," +
                                     (report.Breeder_Licence_no ?? "").Replace(",", " ") + "," + (report.Exchange_Source_no ?? "").Replace(",", " ") + "," +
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
                Header = "Query Type, Query Value, Account Username, Url,Title,State,City,Phone Number,Ad Id,Price,Date Listed,Last Edited,The state where this ad will be found," +
                    "Breed,Size,Pet's Date of Birth,Purebred,Pet Offered By,Microchip no,Pet Age,Rehome From,Condition,Breeder Licence no,Exchange Source no,Description,Image Url,DateTime";

                AccountsInteractedUsers.ToList().ForEach(report =>
                {
                    try
                    {
                        csvData.Add((report.QueryType ?? "") + "," + (report.QueryValue ?? "") + "," +
                                     (report.Url ?? "") + "," + (report.Title ?? "") + "," +
                                     (report.State ?? "") + "," + (report.City ?? "") + "," +
                                     (report.PhoneNumber ?? "") + "," + (report.AdId ?? "") + "," +
                                     (report.Price ?? "" + ",") + "," + (report.Date_Listed ?? "") + "," +
                                     (report.Last_Edited ?? "") + "," + (report.The_state_where_this_ad_will_be_found ?? "") + "," +
                                     (report.Breed ?? "") + "," + (report.Size ?? "") + "," +
                                     (report.Pets_Date_of_Birth ?? "") + "," + (report.Purebred ?? "") + "," +
                                     (report.Pet_Offered_By ?? "") + "," + (report.Microchip_no ?? "") + "," +
                                     (report.Pet_Age ?? "") + "," + (report.Rehome_From ?? "") + "," +
                                     (report.Condition ?? "") + "," + (report.Breeder_Licence_no ?? "") + "," + (report.Exchange_Source_no ?? "") + "," +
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
                    InteractedDataModel.Add(new PetsScraperDetails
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
                        The_state_where_this_ad_will_be_found = report.The_state_where_this_ad_will_be_found,
                        Breed = report.Breed,
                        Size = report.Size,
                        Pets_Date_of_Birth = report.Pets_Date_of_Birth,
                        Purebred = report.Purebred,
                        Pet_Offered_By = report.Pet_Offered_By,
                        Microchip_no = report.Microchip_no,
                        Pet_Age = report.Pet_Age,
                        Rehome_From = report.Rehome_From,
                        Condition = report.Condition,
                        Breeder_Licence_no = report.Breeder_Licence_no,
                        Exchange_Source_no = report.Exchange_Source_no,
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
                    new GridViewColumnDescriptor {ColumnHeaderText = "The state where this ad will be found", ColumnBindingText = "The_state_where_this_ad_will_be_found"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Breed", ColumnBindingText = "Breed"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Size", ColumnBindingText = "Size"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Pets Date of Birth", ColumnBindingText = "Pets_Date_of_Birth"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Purebred", ColumnBindingText = "Purebred"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Pet Offered By", ColumnBindingText = "Pet_Offered_By"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Microchip no", ColumnBindingText = "Microchip_no"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Pet Age", ColumnBindingText = "Pet_Age"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Rehome From", ColumnBindingText = "Rehome_From"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Condition", ColumnBindingText = "Condition"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Breeder_Licence_no", ColumnBindingText = "Breeder_Licence_no"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Exchange Source no", ColumnBindingText = "Exchange_Source_no"},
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
                IList reportDetails = dataBase.GetInteractedData(ActivityType.PetsScraper).ToList();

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
                            The_state_where_this_ad_will_be_found = report.The_state_where_this_ad_will_be_found,
                            Breed = report.Breed,
                            Size = report.Size,
                            Pets_Date_of_Birth = report.Pets_Date_of_Birth,
                            Purebred = report.Purebred,
                            Pet_Offered_By = report.Pet_Offered_By,
                            Microchip_no = report.Microchip_no,
                            Pet_Age = report.Pet_Age,
                            Rehome_From = report.Rehome_From,
                            Condition = report.Condition,
                            Breeder_Licence_no=report.Breeder_Licence_no,
                            Exchange_Source_no=report.Exchange_Source_no,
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
