using GumtreeAUSCore.AusFactories;
using GumtreeAUSCore.AusLibrary.DAL;
using GumtreeAUSCore.AusModel;
using GumtreeAUSCore.AusRequest;
using GumtreeAUSCore.AusResponseHandler.CarsResponseHandler;
using GumtreeDominatorCore.DatabaseHandler.Austables.Account;
using GumtreeDominatorCore.LogHelper;
using GumtreeDominatorCore.Models;
using GumtreeDominatorCore.Process;
using GumtreeDominatorCore.Process.JobLimits;
using GumtreeDominatorCore.Utility;
using System;

namespace GumtreeAUSCore.AusLibrary.Process.CarsProcess
{
    public class CarsScraperProcess : AusJobProcessInteracted<InteractedData>
    {
        private readonly IAusFunct AusFunct;

        public CarsScraperProcess(IProcessScopeModel processScopeModel, IDbAccountServiceScoped _accountService,
            IDbGlobalService _dbGlobalService, IExecutionLimitsManager executionLimitsManager,
            IAusFunct _ausFunct, IAusQueryScraperFactory queryScraperFactory, IAusHttpHelper _httpHelper,
            IAusLoginProcess _ausLoginProcess) : base(processScopeModel, _accountService, _dbGlobalService,
            executionLimitsManager, queryScraperFactory, _httpHelper,
            _ausLoginProcess)
        {
            AusFunct = _ausFunct;

        }

        /// <param name="scrapeResultNew"></param>
        /// <returns></returns>
        public override JobProcessResult PostScrapeProcess(ScrapeResultNew scrapeResultNew)
        {
            var scrapeResult = (AusScrapeResult)scrapeResultNew;
            var ausData = (AusData)scrapeResult.ResultData;           
            JobCancellationTokenSource.Token.ThrowIfCancellationRequested();            
            var jobProcessResult = new JobProcessResult();
            try
            {               
                var response = _browserManager.Scrape(ausData.Url, GumtreeAccountModel);
                var carScraperHandler = new CarScraperResponseHandler(response);
                if (carScraperHandler.Success)
                {
                    GlobusLogHelper.log.Info(Log.ActivitySuccessful,
                        GumtreeAccountModel.AccountBaseModel.AccountNetwork,
                        GumtreeAccountModel.AccountBaseModel.UserName, ActivityType.ToString(),
                        " Url => " + ausData.Url);
                    
                    IncrementCounters();

                    AddFollowedDataToDataBase(scrapeResult, GumtreeAccountModel.AccountBaseModel.UserName, carScraperHandler.DataResult);
                    var AccountModel = new AccountModel(GumtreeAccountModel);

                    jobProcessResult.IsProcessSuceessfull = true;
                }
                else
                {
                    GlobusLogHelper.log.Info(Log.ActivityFailed,
                        GumtreeAccountModel.AccountBaseModel.AccountNetwork,
                        GumtreeAccountModel.AccountBaseModel.UserName, ActivityType.ToString(),
                        " Url => " + ausData.Url);
                    jobProcessResult.IsProcessSuceessfull = false;
                }

                DelayBeforeNextActivity();
            }
            catch (Exception ex)
            {
                return null;
            }

            return jobProcessResult;
        }

        /// <summary>
        /// Add Scraped Data To the Database
        /// </summary>
        /// <param name="scrapeResult"></param>
        /// <param name="username"></param>
        /// <param name="data"></param>
        private void AddFollowedDataToDataBase(ScrapeResultNew scrapeResult, string username, AusScrapedData data)
        {
            try
            {
                var ausdata = (AusData)scrapeResult.ResultData;

                if (!string.IsNullOrEmpty(CampaignId))
                {
                    // Add data to respected campaign InteractedUsers table
                    IDbCampaignService _campaignService = new DbCampaignService(CampaignId);
                    _campaignService.Add(new GumtreeDominatorCore.DatabaseHandler.Austables.Campaign.InteractedData
                    {
                        AccountEmail = username,
                        ActivityType = ActivityType.ToString(),
                        InteractionTime = DateTimeUtilities.GetEpochTime(),
                        QueryType = scrapeResult.QueryInfo.QueryType ?? "",
                        QueryValue = scrapeResult.QueryInfo.QueryValue ?? "",                        
                        Url = ausdata.Url ?? "",
                        State = data.State ?? "",
                        City = data.City ?? "",
                        Price=data.Price ?? "" ,
                        PhoneNumber=data.PhoneNumber??"",
                        Title = data.Title ?? "",
                        AdId=data.AdId ?? "",
                        Date_Listed = data.Date_Listed ?? "",
                        Last_Edited = data.Last_Edited ?? "",
                        Seller_Type = data.Seller_Type ?? "",
                        VehicleModel = data.VehicleModel ?? "",
                        VehicleBodyType = data.VehicleBodyType ?? "",
                        Kilometeres = data.Kilometers ?? "",
                        Drive_Train = data.Drive_Train ?? "",
                        VehicleColour = data.VehicleColour ?? "",
                        Vehicle_StockNumber = data.Vehicle_StockNumber ?? "",
                        Vehicle_RegistrationNumber = data.Vehicle_RegistrationNumber ?? "",
                        Make = data.Make ?? "",
                        Variant = data.Variant ?? "",
                        Year = data.Year ?? "",
                        Transmission = data.Transmission ?? "",
                        Vehicle_FuelType=data.Vehicle_FuelType ?? "",
                        Air_Conditioning=data.Air_Conditioning??"",
                        VIN=data.VIN??"",
                        Listing_Type=data.Listing_Type??"",
                        Caravan_Type=data.Caravan_Type??"",
                        Seating_Capacity=data.Seating_Capacity??"",
                        Sleeping_capacity=data.Sleeping_capacity??"",
                        Registration_Expiry=data.Registration_Expiry??"",
                        Vehicle_Registered=data.Vehicle_Registered??"",
                        Vehicle_Warranty=data.Vehicle_Warranty??"",
                        Condition=data.Condition??"",
                        Truck_Type=data.Truck_Type??"",
                        Truck_Axle_Config=data.Truck_Axle_Config??"",
                        Seller_Licence=data.Seller_Licence??"",
                        Gross_Vehicle_Mass=data.Gross_Vehicle_Mass??"",
                        Bike_Type=data.Bike_Type??"",
                        Bike_Sub_Type=data.Bike_Sub_Type??"",
                        COVID_19_Safety=data.COVID_19_Safety??"",
                        Vehicle_Displacement=data.Displacement??"",
                        ImageUrl = data.ImageUrl ?? "",
                        Description = data.Description ?? ""
                        
                    });
                }

                //Added data to the Account table
                DbAccountService.Add(new InteractedData
                {
                    ActivityType = ActivityType.ToString(),
                    InteractionTime = DateTimeUtilities.GetEpochTime(),
                    QueryType = scrapeResult.QueryInfo.QueryType ?? "",
                    QueryValue = scrapeResult.QueryInfo.QueryValue ?? "",                    
                    Url = ausdata.Url ?? "",
                    State = data.State ?? "",
                    City = data.City ?? "",
                    Price = data.Price ?? "",
                    PhoneNumber = data.PhoneNumber ?? "",
                    Title = data.Title ?? "",
                    AdId = data.AdId ?? "",
                    Date_Listed = data.Date_Listed ?? "",
                    Last_Edited = data.Last_Edited ?? "",
                    Seller_Type = data.Seller_Type ?? "",
                    VehicleModel = data.VehicleModel ?? "",
                    VehicleBodyType = data.VehicleBodyType ?? "",
                    Kilometeres = data.Kilometers ?? "",
                    Drive_Train = data.Drive_Train ?? "",
                    VehicleColour = data.VehicleColour ?? "",
                    Vehicle_StockNumber = data.Vehicle_StockNumber ?? "",
                    Vehicle_RegistrationNumber = data.Vehicle_RegistrationNumber ?? "",
                    Make = data.Make ?? "",
                    Variant = data.Variant ?? "",
                    Year = data.Year ?? "",
                    Transmission = data.Transmission ?? "",
                    Vehicle_FuelType = data.Vehicle_FuelType ?? "",
                    Air_Conditioning = data.Air_Conditioning ?? "",
                    VIN = data.VIN ?? "",
                    Listing_Type = data.Listing_Type ?? "",
                    Caravan_Type = data.Caravan_Type ?? "",
                    Seating_Capacity = data.Seating_Capacity ?? "",
                    Sleeping_capacity = data.Sleeping_capacity ?? "",
                    Registration_Expiry = data.Registration_Expiry ?? "",
                    Vehicle_Registered = data.Vehicle_Registered ?? "",
                    Vehicle_Warranty = data.Vehicle_Warranty ?? "",
                    Condition = data.Condition ?? "",
                    Truck_Type = data.Truck_Type ?? "",
                    Truck_Axle_Config = data.Truck_Axle_Config ?? "",
                    Seller_Licence = data.Seller_Licence ?? "",
                    Gross_Vehicle_Mass = data.Gross_Vehicle_Mass ?? "",
                    Bike_Type = data.Bike_Type ?? "",
                    Bike_Sub_Type = data.Bike_Sub_Type ?? "",
                    COVID_19_Safety = data.COVID_19_Safety ?? "",
                    Vehicle_Displacement = data.Displacement ?? "",
                    ImageUrl = data.ImageUrl ?? "",
                    Description = data.Description ?? ""
                });
            }
            catch (Exception ex)
            {
                GlobusLogHelper.log.Error(Log.CustomMessage, GumtreeAccountModel.AccountBaseModel.AccountNetwork,
                    GumtreeAccountModel.AccountBaseModel.UserName, ex.Message + " " + ex.StackTrace);
            }
        }
    }
}
