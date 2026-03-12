using GumtreeAUSCore.AusFactories;
using GumtreeAUSCore.AusLibrary.DAL;
using GumtreeAUSCore.AusModel;
using GumtreeAUSCore.AusRequest;
using GumtreeAUSCore.AusResponseHandler.BoatsAndJetSkisResponseHandler;
using GumtreeDominatorCore.DatabaseHandler.Austables.Account;
using GumtreeDominatorCore.LogHelper;
using GumtreeDominatorCore.Models;
using GumtreeDominatorCore.Process;
using GumtreeDominatorCore.Process.JobLimits;
using GumtreeDominatorCore.Utility;
using System;

namespace GumtreeAUSCore.AusLibrary.Process.BoatsAndJetSkisProcess
{
   
    public class BoatsAndJetSkisScraperProcess : AusJobProcessInteracted<InteractedData>
    {
        private readonly IAusFunct AusFunct;
        public BoatsAndJetSkisScraperProcess(IProcessScopeModel processScopeModel, IDbAccountServiceScoped _accountService,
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
                var boatsandjetskisScraperHandler = new BoatsAndJetSkisScraperResponseHandler(response);
                if (boatsandjetskisScraperHandler.Success)
                {
                    GlobusLogHelper.log.Info(Log.ActivitySuccessful,
                        GumtreeAccountModel.AccountBaseModel.AccountNetwork,
                        GumtreeAccountModel.AccountBaseModel.UserName, ActivityType.ToString(),
                        " Url => " + ausData.Url);

                    IncrementCounters();

                    AddFollowedDataToDataBase(scrapeResult, GumtreeAccountModel.AccountBaseModel.UserName, boatsandjetskisScraperHandler.DataResult);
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
                        Price = data.Price ?? "",
                        PhoneNumber = data.PhoneNumber ?? "",
                        Title = data.Title ?? "",
                        AdId = data.AdId ?? "",
                        Date_Listed = data.Date_Listed ?? "",
                        Last_Edited = data.Last_Edited ?? "",
                        Hull_Year=data.Hull_Year??"",
                        Hull_Type=data.Hull_Type??"",
                        Listing_Type=data.Listing_Type??"",
                        Make=data.Make??"",
                        Length=data.Length??"",
                        Seats=data.Seats??"",
                        For_Sale_By=data.For_Sale_By??"",
                        Displacement=data.Displacement??"",
                        Condition = data.Condition ?? "",
                        Year=data.Year??"",
                        COVID_19_Safety = data.COVID_19_Safety ?? "",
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
                    Hull_Year = data.Hull_Year ?? "",
                    Hull_Type = data.Hull_Type ?? "",
                    Listing_Type = data.Listing_Type ?? "",
                    Make = data.Make ?? "",
                    Length = data.Length ?? "",
                    Seats = data.Seats ?? "",
                    For_Sale_By = data.For_Sale_By ?? "",
                    Displacement = data.Displacement ?? "",
                    Condition = data.Condition ?? "",
                    Year=data.Year??"",
                    COVID_19_Safety = data.COVID_19_Safety ?? "",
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
