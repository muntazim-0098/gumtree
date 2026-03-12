using GumtreeDominatorCore.DatabaseHandler.UKtables.Account;
using GumtreeDominatorCore.LogHelper;
using GumtreeDominatorCore.Models;
using GumtreeDominatorCore.Process;
using GumtreeDominatorCore.Process.JobLimits;
using GumtreeDominatorCore.Utility;
using GumtreeUKCore.UKFactories;
using GumtreeUKCore.UKLibrary.DAL;
using GumtreeUKCore.UKModel;
using GumtreeUKCore.UkRequest;
using System;

namespace GumtreeUKCore.UKLibrary.Process
{
    public class CarScraperProcess : UkJobProcessInteracted<InteractedData>
    {
        private readonly IUkFunct UKFunct;

        public CarScraperProcess(IProcessScopeModel processScopeModel, IDbAccountServiceScoped _accountService,
            IDbGlobalService _dbGlobalService, IExecutionLimitsManager executionLimitsManager,
            IUkFunct _ukFunct, IUkQueryScraperFactory queryScraperFactory, IUkHttpHelper _httpHelper,
            IUkLoginProcess _ukLoginProcess) : base(processScopeModel, _accountService, _dbGlobalService,
            executionLimitsManager, queryScraperFactory, _httpHelper,
            _ukLoginProcess)
        {
            UKFunct = _ukFunct;
           
        }
               
        /// <param name="scrapeResultNew"></param>
        /// <returns></returns>
        public override JobProcessResult PostScrapeProcess(ScrapeResultNew scrapeResultNew)
        {
            var scrapeResult = (UkScrapeResult)scrapeResultNew;
            var ukData = (UkData)scrapeResult.ResultData;            
            JobCancellationTokenSource.Token.ThrowIfCancellationRequested();           
            var jobProcessResult = new JobProcessResult();
            try
            {               
                var response = _browserManager.Scrape(ukData.Url);
                var carScraperHandler = new UkResponseHandler.CarScraperResponseHandler(response);
                if (carScraperHandler.Success)
                {
                    GlobusLogHelper.log.Info(Log.ActivitySuccessful,
                        GumtreeAccountModel.AccountBaseModel.AccountNetwork,
                        GumtreeAccountModel.AccountBaseModel.UserName, ActivityType.ToString(),
                        " Url => " + ukData.Url);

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
                       " Url => " + ukData.Url);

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
        private void AddFollowedDataToDataBase(ScrapeResultNew scrapeResult, string username, UkScrapedData data)
        {
            try
            {
                var ukdata = (UkData)scrapeResult.ResultData;


                if (!string.IsNullOrEmpty(CampaignId))
                {
                    // Add data to respected campaign InteractedUsers table
                    IDbCampaignService _campaignService = new DbCampaignService(CampaignId);
                    _campaignService.Add(new GumtreeDominatorCore.DatabaseHandler.UKtables.Campaign.InteractedData
                    {
                        AccountEmail = username,
                        ActivityType = ActivityType.ToString(),
                        InteractionTime = DateTimeUtilities.GetEpochTime(),
                        QueryType = scrapeResult.QueryInfo.QueryType ?? "",
                        QueryValue = scrapeResult.QueryInfo.QueryValue ?? "",
                        Url = ukdata.Url ?? "",
                        MotorBodyType = data.MotorBodyType ?? "",
                        MotorEngineSize = data.MotorEngineSize ?? "",
                        MotorColor = data.MotorColor ?? "",
                        MotorFuelType = data.MotorFuelType ?? "",
                        MotorMake = data.MotorMake ?? "",
                        MotorManufactureYear = data.MotorManufactureYear ?? "",
                        MotorMileage = data.MotorMileage ?? "",
                        MotorModel = data.MotorModel ?? "",
                        MotorTransmission = data.MotorTransmission ?? "",
                        Price = data.Price ?? "",
                        PhoneNumber = data.PhoneNumber ?? "",
                        Posted = data.Posted ?? "",
                        SellerType = data.SellerType ?? "",                                   
                        State = data.State ?? "",
                        Title = data.Title ?? "",
                        PCID=data.PCID ?? "",
                        City = data.City ?? "",
                        Description = data.Description ?? "",
                        ImageUrl = data.ImageUrl ?? "",
                        Sellar_Name = data.SellerName ?? "",
                        Location_PostCode = data.Location_PostCode ?? "",

                    });
                }

                //Added data to the Account table
                DbAccountService.Add(new InteractedData
                {
                    ActivityType = ActivityType.ToString(),
                    InteractionTime = DateTimeUtilities.GetEpochTime(),
                    QueryType = scrapeResult.QueryInfo.QueryType ?? "",
                    QueryValue = scrapeResult.QueryInfo.QueryValue ?? "",
                    Url = ukdata.Url ?? "",
                    MotorBodyType = data.MotorBodyType ?? "",
                    MotorEngineSize = data.MotorEngineSize ?? "",
                    MotorColor = data.MotorColor ?? "",
                    MotorFuelType = data.MotorFuelType ?? "",
                    MotorMake = data.MotorMake ?? "",
                    MotorManufactureYear = data.MotorManufactureYear ?? "",
                    MotorMileage = data.MotorMileage ?? "",
                    MotorModel = data.MotorModel ?? "",
                    MotorTransmission = data.MotorTransmission ?? "",
                    Price = data.Price ?? "",
                    PhoneNumber = data.PhoneNumber ?? "",
                    Posted = data.Posted ?? "",
                    State = data.State ?? "",
                    Title = data.Title ?? "",
                    PCID = data.PCID ?? "",
                    City = data.City ?? "",
                    Description = data.Description ?? "",
                    ImageUrl = data.ImageUrl ?? "",
                    Sellar_Name = data.SellerName ?? "",
                    Location_PostCode = data.Location_PostCode ?? "",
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
