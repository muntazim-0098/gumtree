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

namespace GumtreeUKUI.Utility.CarScraper
{
    public class CarScraperReport : IUkReportFactory
    {
        public static ObservableCollection<CarScraperDetails> InteractedDataModel =
            new ObservableCollection<CarScraperDetails>();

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
                Header = "Query Type, Query Value, Account Username, Url,Title,State,City,Post Code,Seller Name,Phone Number,Price,Posted,Fuel Type,Manufacture Year,Body Type,Color,Mileage,Transmission" +
                    ",Engine Size,Seller Type,PCID,Description,ImageUrl, Date";
                InteractedDataModel.ToList().ForEach(report =>
                {
                    try
                    {
                        csvData.Add((report.QueryType ?? " ") + "," + (report.QueryValue ?? " ").Replace(",", " ") + "," + (report.AccountName ?? "").Replace(",", " ") + "," +
                                    (report.Url ?? "").Replace(",", " ") + "," + (report.Title ?? "").Replace(",", " ") + "," +
                                    (report.State ?? "").Replace(",", " ") + "," + (report.City ?? "").Replace(",", " ") + "," +
                                    (report.postcode ?? "").Replace(",", " ") + "," + (report.SellerName ?? "").Replace(",", " ") + "," +
                                    (report.PhoneNumber ?? "").Replace(",", " ") + "," + (report.Price ?? "").Replace(",", "") + "," +
                                    (report.Posted ?? "" + ",").Replace(",", " ") + "," + (report.MotorFuelType ?? " ").Replace(",", " ") + "," +
                                    (report.MotorManufactureYear ?? "").Replace(",", " ") + "," + 
                                    (report.MotorBodyType ?? "").Replace(",", " ") + "," + (report.MotorColor ?? " ").Replace(",", " ") + "," +
                                    (report.MotorMileage ?? "").Replace(",", " ") + "," + (report.MotorTransmission ?? " ").Replace(",", " ") + "," +
                                    (report.MotorEngineSize ?? "").Replace(",", " ") + "," + (report.SellerType ?? "").Replace(",", " ") + "," +
                                    (report.PCID ?? "").Replace(",", " ") + "," +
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
                Header = "Query Type, Query Value, Url,Title,State,City,Post Code,Seller Name,Phone Number,Price,Posted,Fuel Type,Manufacture Year,Body Type,Color,Mileage,Transmission,Engine Size,Seller Type,PCID,Description,ImageUrl, Date";

                AccountsInteractedUsers.ToList().ForEach(report =>
                {
                    try
                    {
                        csvData.Add((report.QueryType ?? "") + "," + (report.QueryValue ?? "") + "," +
                                     (report.Url ?? "") + "," + (report.Title ?? "") + "," +
                                     (report.State ?? "") + "," + (report.City ?? "") + "," +
                                     (report.Location_PostCode ?? "") + "," + (report.Sellar_Name ?? "") + "," +
                                     (report.PhoneNumber ?? "") + "," + (report.Price ?? "") + "," +
                                     (report.Posted ?? "" + ",") + "," + (report.MotorFuelType ?? "") + "," +
                                     (report.MotorManufactureYear ?? "") + "," + 
                                     (report.MotorBodyType ?? "") + "," + (report.MotorColor ?? "") + "," +
                                     (report.MotorMileage ?? "") + "," + (report.MotorTransmission ?? "") + "," +
                                     (report.MotorEngineSize ?? "") + "," + (report.SellerType ?? "") + "," +
                                     (report.PCID ?? "") + "," +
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
                    InteractedDataModel.Add(new CarScraperDetails
                    {
                        Id = report.Id,
                        AccountName = report.AccountEmail,
                        InteractionTime = report.InteractionTime.EpochToDateTimeUtc() + forLocalTime,
                        QueryType = report.QueryType,
                        QueryValue = report.QueryValue,
                        Url = report.Url,
                        Title = report.Title,
                        State = report.State,
                        City = report.City,
                        postcode = report.Location_PostCode,
                        SellerName = report.Sellar_Name,
                        PhoneNumber = report.PhoneNumber,
                        Price = report.Price,
                        Posted = report.Posted,
                        MotorFuelType = report.MotorFuelType,
                        MotorManufactureYear = report.MotorManufactureYear,
                        //MotorModel = report.MotorModel,
                        MotorBodyType = report.MotorBodyType,
                        MotorColor = report.MotorColor,
                        MotorMileage = report.MotorMileage,
                        MotorTransmission = report.MotorTransmission,
                        MotorEngineSize = report.MotorEngineSize,
                        SellerType = report.SellerType,
                        PCID=report.PCID,
                        Description = report.Description,
                        ImageUrl = report.ImageUrl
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
                    new GridViewColumnDescriptor {ColumnHeaderText = "Price", ColumnBindingText = "Price"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Posted", ColumnBindingText = "Posted"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Fuel Type", ColumnBindingText = "MotorFuelType"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "ManufactureYear", ColumnBindingText = "MotorManufactureYear"},                    
                    new GridViewColumnDescriptor {ColumnHeaderText = "Body Type", ColumnBindingText = "MotorBodyType"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Color", ColumnBindingText = "MotorColor"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Mileage", ColumnBindingText = "MotorMileage"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Transmission", ColumnBindingText = "MotorTransmission"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Engine Size", ColumnBindingText = "MotorEngineSize"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Seller Type", ColumnBindingText = "SellerType"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "PCID", ColumnBindingText = "PCID"},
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
                IList reportDetails = dataBase.GetInteractedData(ActivityType.CarScraper).ToList();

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
                            Price = report.Price,
                            Posted = report.Posted,
                            MotorFuelType = report.MotorFuelType,
                            MotorManufactureYear = report.MotorManufactureYear,
                            //MotorModel = report.MotorModel,
                            MotorBodyType = report.MotorBodyType,
                            MotorColor = report.MotorColor,
                            MotorMileage = report.MotorMileage,
                            MotorTransmission = report.MotorTransmission,
                            MotorEngineSize = report.MotorEngineSize,
                            SellerType = report.SellerType,
                            PCID=report.PCID,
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
