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



namespace GumtreeAUSUI.Utility.CarScraper
{

    public class CarScraperReport : IAusReportFactory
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
                Header = "Query Type, Query Value, Account Username, Url,Title,State,City,Phone Number,Ad Id,Price,Date Listed,Last Edited,Seller Type," +
                    "Model,Body Type,Kilometeres,Drive Train,Color,Stock Number,Registration Number,Make,Variant,Year,Transmission,Fuel Type,Air Conditioning,"+
                    "VIN,Listing type,Caravan Type,Seating Capacity,Sleeping Capacity,Registration Expiry,Registered,Warranty,Condition,"+
                    "Truck Type,Truck Axle Config,Gross Vehicle Mass(GVM),Bike Type,Bike SubType,Displacement,Seller Licence,COVID-19 Safety,Description,Image Url,DateTime";

                InteractedDataModel.ToList().ForEach(report =>
                {
                    try
                    {
                        csvData.Add((report.QueryType ?? " ") + "," + (report.QueryValue ?? " ").Replace(",", " ") + "," + (report.AccountName ?? "").Replace(",", " ") + "," +
                                    (report.Url ?? "").Replace(",", " ") + "," + (report.Title ?? "").Replace(",", " ") + "," +
                                    (report.State ?? "").Replace(",", " ") + "," + (report.City ?? "").Replace(",", " ") + "," +
                                    (report.PhoneNumber ?? "").Replace(",", " ") + "," + (report.AdId ?? "").Replace(",", " ") + "," + (report.Price ?? "").Replace(",", "") + "," +
                                    (report.Date_Listed ?? "").Replace(",", " ") + "," + (report.Last_Edited ?? "").Replace(",", "") + "," +
                                    (report.Seller_Type ?? "").Replace(",", " ") + "," + (report.VehicleModel ?? "").Replace(",", "") + "," +
                                    (report.VehicleBodyType ?? "").Replace(",", " ") + "," + (report.Kilometeres ?? "").Replace(",", "") + "," +
                                    (report.Drive_Train ?? "").Replace(",", " ") + "," + (report.VehicleColour ?? "").Replace(",", "") + "," +
                                    (report.Vehicle_StockNumber ?? "").Replace(",", " ") + "," + (report.Vehicle_RegistrationNumber ?? "").Replace(",", "") + "," +
                                    (report.Make ?? "").Replace(",", " ") + "," + (report.Variant ?? "").Replace(",", "") + "," +
                                    (report.Year ?? "").Replace(",", " ") + "," + (report.Transmission ?? "").Replace(",", "") + "," +
                                    (report.Vehicle_FuelType ?? "").Replace(",", " ") + "," + (report.Air_Conditioning ?? "").Replace(",", "") + "," +
                                    (report.VIN ?? "").Replace(",", " ") + "," + (report.Listing_Type ?? "").Replace(",", "") + "," +
                                    (report.Caravan_Type ?? "").Replace(",", " ") + "," + (report.Seating_Capacity ?? "").Replace(",", "") + "," +
                                    (report.Sleeping_capacity ?? "").Replace(",", " ") + "," + (report.Registration_Expiry ?? "").Replace(",", "") + "," +
                                    (report.Vehicle_Registered ?? "").Replace(",", " ") + "," + (report.Vehicle_Warranty ?? "").Replace(",", "") + "," +
                                    (report.vehicle_Condition ?? "").Replace(",", " ") + "," + (report.Truck_Type ?? "").Replace(",", "") + "," + (report.Truck_Axle_Config ?? "").Replace(",", "") + "," +
                                    (report.Gross_Vehicle_Mass ?? "").Replace(",", " ") + "," + (report.Bike_Type ?? "").Replace(",", "") + "," +
                                    (report.Bike_Sub_Type ?? "").Replace(",", " ") + "," + (report.Vehicle_Displacement ?? "").Replace(",", "") + "," + 
                                    (report.Seller_Licence ?? "").Replace(",", "") + "," + (report.COVID_19_Safety ?? "").Replace(",", "") + "," +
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
                Header = "Query Type, Query Value, Url,Title,State,City,Phone Number,Ad Id,Price,Date Listed,Last Edited,Seller Type," +
                    "Model,Body Type,Kilometeres,Drive Train,Color,Stock Number,Registration Number,Make,Variant,Year,Transmission,Fuel Type,Air Conditioning," +
                    "VIN,Listing type,Caravan Type,Seating Capacity,Sleeping Capacity,Registration Expiry,Registered,Warranty,Condition," +
                    "Truck Type,Truck Axle Config,Gross Vehicle Mass(GVM),Bike Type,Bike SubType,Displacement,Seller Licence,COVID-19 Safety,Description,Image Url,DateTime";

                AccountsInteractedUsers.ToList().ForEach(report =>
                {
                    try
                    {
                        csvData.Add((report.QueryType ?? "") + "," + (report.QueryValue ?? "") + "," +
                                     (report.Url ?? "") + "," + (report.Title ?? "") + "," +
                                     (report.State ?? "") + "," + (report.City ?? "") + "," +
                                     (report.PhoneNumber ?? "") + "," + (report.AdId ?? "") + "," +
                                     (report.Price ?? "" + ",") + "," + (report.Date_Listed ?? "") + "," +
                                     (report.Last_Edited ?? "") + "," + (report.Seller_Type ?? "") + "," +
                                     (report.VehicleModel ?? "") + "," + (report.VehicleBodyType ?? "") + "," +
                                     (report.Kilometeres ?? "") + "," + (report.Drive_Train ?? "") + "," +
                                     (report.VehicleColour ?? "") + "," + (report.Vehicle_StockNumber ?? "") + "," +
                                     (report.Vehicle_RegistrationNumber ?? "") + "," + (report.Make ?? "") + "," +
                                     (report.Variant ?? "") + "," + (report.Year ?? "") + "," +
                                     (report.Transmission ?? "") + "," + (report.Vehicle_FuelType ?? "") + "," +
                                     (report.Air_Conditioning ?? "") + ","+ (report.VIN ?? "") + "," +
                                     (report.Listing_Type ?? "") + "," + (report.Caravan_Type ?? "") + "," +
                                     (report.Seating_Capacity ?? "") + "," + (report.Sleeping_capacity ?? "") + "," +
                                     (report.Registration_Expiry ?? "") + "," + (report.Vehicle_Registered ?? "") + "," +
                                     (report.Vehicle_Warranty ?? "") + "," + (report.Condition ?? "") + "," +
                                     (report.Truck_Type ?? "") + "," + (report.Truck_Axle_Config ?? "") + "," +
                                     (report.Gross_Vehicle_Mass ?? "") + "," + (report.Bike_Type ?? "") + "," +
                                     (report.Bike_Sub_Type ?? "") + "," + (report.Vehicle_Displacement ?? "") + "," + (report.Seller_Licence ?? "") + "," + (report.COVID_19_Safety ?? "") + "," +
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
                        QueryType = report.QueryType,
                        QueryValue = report.QueryValue,
                        Url = report.Url,
                        Title = report.Title,
                        State = report.State,
                        City = report.City,
                        PhoneNumber = report.PhoneNumber,
                        AdId=report.AdId,
                        Price = report.Price,
                        Date_Listed=report.Date_Listed,
                        Last_Edited=report.Last_Edited,
                        Seller_Type=report.Seller_Type,
                        VehicleModel=report.VehicleModel,
                        VehicleBodyType=report.VehicleBodyType,
                        Kilometeres = report.Kilometeres,
                        Drive_Train=report.Drive_Train,
                        VehicleColour=report.VehicleColour,
                        Vehicle_StockNumber=report.Vehicle_StockNumber,
                        Vehicle_RegistrationNumber=report.Vehicle_RegistrationNumber,
                        Make=report.Make,
                        Variant=report.Variant,
                        Year=report.Year,
                        Transmission=report.Transmission,
                        Vehicle_FuelType=report.Vehicle_FuelType,
                        VIN = report.VIN,
                        Listing_Type=report.Listing_Type,
                        Caravan_Type=report.Caravan_Type,
                        Seating_Capacity=report.Seating_Capacity,
                        Sleeping_capacity=report.Sleeping_capacity,
                        Registration_Expiry=report.Registration_Expiry,
                        Vehicle_Registered=report.Vehicle_Registered,
                        Vehicle_Warranty=report.Vehicle_Warranty,
                        vehicle_Condition = report.Condition,
                        Air_Conditioning =report.Air_Conditioning,                        
                        Truck_Type=report.Truck_Type,
                        Truck_Axle_Config=report.Truck_Axle_Config,
                        Gross_Vehicle_Mass=report.Gross_Vehicle_Mass,
                        Bike_Type=report.Bike_Type,
                        Bike_Sub_Type=report.Bike_Sub_Type,
                        Vehicle_Displacement = report.Vehicle_Displacement,
                        Seller_Licence=report.Seller_Licence,
                        COVID_19_Safety=report.COVID_19_Safety,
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
                    new GridViewColumnDescriptor {ColumnHeaderText = "Seller Type", ColumnBindingText = "Seller_Type"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Model", ColumnBindingText = "VehicleModel"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Body Type", ColumnBindingText = "VehicleBodyType"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Kilometeres(KM's)", ColumnBindingText = "Kilometeres"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Drive Train", ColumnBindingText = "Drive_Train"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Color", ColumnBindingText = "VehicleColour"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "StockNumber", ColumnBindingText = "Vehicle_StockNumber"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "RegistrationNumber", ColumnBindingText = "Vehicle_RegistrationNumber"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Make", ColumnBindingText = "Make"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Variant", ColumnBindingText = "Variant"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Year", ColumnBindingText = "Year"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Transmission", ColumnBindingText = "Transmission"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "FuelType", ColumnBindingText = "Vehicle_FuelType"},                    
                    new GridViewColumnDescriptor {ColumnHeaderText = "Air Conditioning", ColumnBindingText = "Air_Conditioning"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "VIN", ColumnBindingText = "VIN"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Listing Type", ColumnBindingText = "Listing_Type"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Caravan Type", ColumnBindingText = "Caravan_Type"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Seating Capacity", ColumnBindingText = "Seating_Capacity"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Sleeping capacity", ColumnBindingText = "Sleeping_capacity"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Registration Expiry", ColumnBindingText = "Registration_Expiry"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Registered", ColumnBindingText = "Vehicle_Registered"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Warranty", ColumnBindingText = "Vehicle_Warranty"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Condition", ColumnBindingText = "vehicle_Condition"},     
                    new GridViewColumnDescriptor {ColumnHeaderText = "Truck Type", ColumnBindingText = "Truck_Type"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Truck Axle Config", ColumnBindingText = "Truck_Axle_Config"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Gross Vehicle Mass", ColumnBindingText = "Gross_Vehicle_Mass"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Bike Type", ColumnBindingText = "Bike_Type"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Bike SubType", ColumnBindingText = "Bike_Sub_Type"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Displacement", ColumnBindingText = "Vehicle_Displacement"},
                    new GridViewColumnDescriptor {ColumnHeaderText = "Seller Licence", ColumnBindingText = "Seller_Licence"},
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
                            Url = report.Url,
                            Title = report.Title,
                            State = report.State,
                            City = report.City,
                            PhoneNumber = report.PhoneNumber,
                            AdId = report.AdId,
                            Price = report.Price,
                            Date_Listed = report.Date_Listed,
                            Last_Edited = report.Last_Edited,
                            Seller_Type = report.Seller_Type,
                            VehicleModel = report.VehicleModel,
                            VehicleBodyType = report.VehicleBodyType,
                            Kilometeres = report.Kilometeres,
                            Drive_Train = report.Drive_Train,
                            VehicleColour = report.VehicleColour,
                            Vehicle_StockNumber = report.Vehicle_StockNumber,
                            Vehicle_RegistrationNumber = report.Vehicle_RegistrationNumber,
                            Make = report.Make,
                            Variant = report.Variant,
                            Year = report.Year,
                            Transmission = report.Transmission,
                            Vehicle_FuelType = report.Vehicle_FuelType,
                            VIN = report.VIN,
                            Listing_Type = report.Listing_Type,
                            Caravan_Type = report.Caravan_Type,
                            Seating_Capacity = report.Seating_Capacity,
                            Sleeping_capacity = report.Sleeping_capacity,
                            Registration_Expiry = report.Registration_Expiry,
                            Vehicle_Registered = report.Vehicle_Registered,
                            Vehicle_Warranty = report.Vehicle_Warranty,
                            Condition = report.Condition,
                            Air_Conditioning = report.Air_Conditioning,
                            Truck_Type = report.Truck_Type,
                            Truck_Axle_Config = report.Truck_Axle_Config,
                            Gross_Vehicle_Mass = report.Gross_Vehicle_Mass,
                            Bike_Type = report.Bike_Type,
                            Bike_Sub_Type = report.Bike_Sub_Type,
                            Vehicle_Displacement = report.Vehicle_Displacement,
                            Seller_Licence = report.Seller_Licence,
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
