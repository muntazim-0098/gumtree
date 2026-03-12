using CommonServiceLocator;
using GumtreeAUSCore.AusFactories;
using GumtreeAUSCore.AusLibrary.DAL;
using GumtreeAUSCore.AusModel;
using GumtreeAUSCore.AusRequest;
using GumtreeAUSCore.AusResponseHandler;
using GumtreeAUSCore.AusViewModel.AdPost;
using GumtreeAUSCore.Interface;
using GumtreeDominatorCore.DatabaseHandler.Austables.Account;
using GumtreeDominatorCore.LogHelper;
using GumtreeDominatorCore.Models;
using GumtreeDominatorCore.Models.AusModel;
using GumtreeDominatorCore.Process;
using GumtreeDominatorCore.Process.JobLimits;
using GumtreeDominatorCore.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeAUSCore.AusLibrary.Process.AdPost
{
    
    public class AusAdPostProcess : AusJobProcessInteracted<InteractedData>
    {
        private readonly IAusFunct AUSFunct;

        public AusAdPostProcess(IProcessScopeModel processScopeModel, IDbAccountServiceScoped _accountService,
            IDbGlobalService _dbGlobalService, IExecutionLimitsManager executionLimitsManager,
            IAusFunct _ausFunct, IAusQueryScraperFactory queryScraperFactory, IAusHttpHelper _httpHelper,
            IAusLoginProcess _ausLoginProcess) : base(processScopeModel, _accountService, _dbGlobalService,
            executionLimitsManager, queryScraperFactory, _httpHelper,
            _ausLoginProcess)
        {
            AUSFunct = _ausFunct;

        }


        public override JobProcessResult PostScrapeProcess(ScrapeResultNew scrapeResultNew)
        {
            
            //var ViewModel = ServiceLocator.Current.GetInstance<IAusAdPostsViewModel>();
            var jobProcessResult = new JobProcessResult();
            var createPostInfo = (AusCreateAdPostInfo)scrapeResultNew.ResPost;            
            JobCancellationTokenSource.Token.ThrowIfCancellationRequested();
            GlobusLogHelper.log.Info(Log.StartedActivity, GumtreeAccountModel.AccountBaseModel.AccountNetwork,
               GumtreeAccountModel.AccountBaseModel.UserName, ActivityType, GumtreeAccountModel.AccountBaseModel.UserName);
            try
            {
                var response = _browserManager.PublishAdPost(createPostInfo, GumtreeAccountModel);
                if (response.Success)
                {
                    GlobusLogHelper.log.Info(Log.CustomMessage,
                                   GumtreeAccountModel.AccountBaseModel.AccountNetwork,
                                   GumtreeAccountModel.UserName, ActivityType.ToString(),
                                   $"Successfully To Post Ad ");


                    IncrementCounters();
                    AddFollowedDataToDataBase(scrapeResultNew, createPostInfo, GumtreeAccountModel.AccountBaseModel.UserName, response);
                    jobProcessResult.IsProcessSuceessfull = true;
                }
                else
                {
                    GlobusLogHelper.log.Info(Log.CustomMessage,
                                  GumtreeAccountModel.AccountBaseModel.AccountNetwork,
                                  GumtreeAccountModel.UserName, ActivityType.ToString(),
                                  $"Failed To Post Ad");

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
        private void AddFollowedDataToDataBase(ScrapeResultNew scrapeResult, AusCreateAdPostInfo createAdPostInfo, string username, AusAdPostResponseHandler adpostresponseHandler)
        {
            try
            {
                if (!string.IsNullOrEmpty(CampaignId))
                {
                    // Add data to respected campaign InteractedUsers table
                    IDbCampaignService _campaignService = new DbCampaignService(CampaignId);
                    _campaignService.Add(new GumtreeDominatorCore.DatabaseHandler.Austables.Campaign.AusAdPostDataBaseTables
                    {

                        AccountEmail = username,
                        ActivityType = ActivityType.ToString(),
                        InteractionTime = DateTimeUtilities.GetEpochTime(),
                        AdTitle = createAdPostInfo.AdTitle ?? "",
                        Main_category = createAdPostInfo.Primarycategory ?? "",
                        Sub_category=createAdPostInfo.Secondarycategory??"",
                        TertialryCategory= createAdPostInfo.Tertiarycategory??"",
                        Description = createAdPostInfo.Description ?? "",
                        ImagePath = createAdPostInfo.ImagePath ?? "",
                        Price = createAdPostInfo.Price ?? "",
                        PhoneNumber = createAdPostInfo.PhoneNumber ?? "",
                        Location=createAdPostInfo.Location??"",
                        website=createAdPostInfo.Website??"",
                        adId = adpostresponseHandler.Adid ?? "",
                        PostedUrl = adpostresponseHandler.postedurl ?? "",

                    });
                }

                //Added data to the Account table
                DbAccountService.Add(new AusAdPostDataBaseTables
                {
                    ActivityType = ActivityType.ToString(),
                    InteractionTime = DateTimeUtilities.GetEpochTime(),
                    AdTitle = createAdPostInfo.AdTitle ?? "",
                    Main_category = createAdPostInfo.Primarycategory ?? "",
                    Sub_category = createAdPostInfo.Secondarycategory ?? "",
                    TertialryCategory = createAdPostInfo.Tertiarycategory ?? "",
                    Description = createAdPostInfo.Description ?? "",
                    ImagePath = createAdPostInfo.ImagePath ?? "",
                    Price = createAdPostInfo.Price ?? "",
                    PhoneNumber = createAdPostInfo.PhoneNumber ?? "",
                    Location = createAdPostInfo.Location ?? "",
                    website = createAdPostInfo.Website ?? "",
                    adId = adpostresponseHandler.Adid ?? "",
                    PostedUrl = adpostresponseHandler.postedurl ?? "",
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
