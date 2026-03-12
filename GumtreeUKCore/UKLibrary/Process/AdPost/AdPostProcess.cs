using GumtreeDominatorCore.DatabaseHandler.UKtables.Account;
using GumtreeDominatorCore.LogHelper;
using GumtreeDominatorCore.Models;
using GumtreeDominatorCore.Models.Ukmodel;
using GumtreeDominatorCore.Process;
using GumtreeDominatorCore.Process.JobLimits;
using GumtreeDominatorCore.Utility;
using GumtreeUKCore.UKFactories;
using GumtreeUKCore.UKLibrary.DAL;
using GumtreeUKCore.UKModel;
using GumtreeUKCore.UkRequest;
using GumtreeUKCore.UkResponseHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeUKCore.UKLibrary.Process.AdPost
{


    public class AdPostProcess : UkJobProcessInteracted<InteractedData>
    {
        private readonly IUkFunct UKFunct;

        public AdPostProcess(IProcessScopeModel processScopeModel, IDbAccountServiceScoped _accountService,
            IDbGlobalService _dbGlobalService, IExecutionLimitsManager executionLimitsManager,
            IUkFunct _ukFunct, IUkQueryScraperFactory queryScraperFactory, IUkHttpHelper _httpHelper,
            IUkLoginProcess _ukLoginProcess) : base(processScopeModel, _accountService, _dbGlobalService,
            executionLimitsManager, queryScraperFactory, _httpHelper,
            _ukLoginProcess)
        {
            UKFunct = _ukFunct;

        }


        public override JobProcessResult PostScrapeProcess(ScrapeResultNew scrapeResultNew)
        {
            var jobProcessResult = new JobProcessResult();
            var createPostInfo = (CreateAdPostInfo)scrapeResultNew.ResPost;
            JobCancellationTokenSource.Token.ThrowIfCancellationRequested();
            GlobusLogHelper.log.Info(Log.StartedActivity, GumtreeAccountModel.AccountBaseModel.AccountNetwork,
               GumtreeAccountModel.AccountBaseModel.UserName, ActivityType, GumtreeAccountModel.AccountBaseModel.UserName);
            try
            {
                if (GumtreeAccountModel.AccountBaseModel.UserName == createPostInfo.AccountName)
                {
                    var response = _browserManager.PublishAdPost(createPostInfo, GumtreeAccountModel);
                    if (response.Success)
                    {
                        GlobusLogHelper.log.Info(Log.CustomMessage,
                                       GumtreeAccountModel.AccountBaseModel.AccountNetwork,
                                       GumtreeAccountModel.UserName, ActivityType.ToString(),
                                       $"Successfully To Post Ad for =>" + createPostInfo.AdTitle.ToString());


                        IncrementCounters();
                        AddFollowedDataToDataBase(scrapeResultNew, createPostInfo, GumtreeAccountModel.AccountBaseModel.UserName, response);
                        jobProcessResult.IsProcessSuceessfull = true;
                    }
                    else
                    {
                        GlobusLogHelper.log.Info(Log.CustomMessage,
                                      GumtreeAccountModel.AccountBaseModel.AccountNetwork,
                                      GumtreeAccountModel.UserName, ActivityType.ToString(),
                                      $"Failed To Post Ad for =>" + createPostInfo.AdTitle.ToString());

                        jobProcessResult.IsProcessSuceessfull = false;
                    }
                    DelayBeforeNextActivity();
                }
                else
                {
                    GlobusLogHelper.log.Info(Log.CustomMessage,
                                  GumtreeAccountModel.AccountBaseModel.AccountNetwork,
                                  GumtreeAccountModel.UserName, ActivityType.ToString(),
                                  $"You are Trying to post with different account({createPostInfo.AccountName}). Please Select Correct Account");
                }                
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
        private void AddFollowedDataToDataBase(ScrapeResultNew scrapeResult, CreateAdPostInfo createAdPostInfo, string username, AdPostResponseHandler adpostresponseHandler)
        {
            try
            {


                if (!string.IsNullOrEmpty(CampaignId))
                {
                    // Add data to respected campaign InteractedUsers table
                    IDbCampaignService _campaignService = new DbCampaignService(CampaignId);
                    _campaignService.Add(new GumtreeDominatorCore.DatabaseHandler.UKtables.Campaign.AdPostData
                    {

                        AccountEmail = username,
                        ActivityType = ActivityType.ToString(),
                        InteractionTime = DateTimeUtilities.GetEpochTime(),
                        Keyword = createAdPostInfo.Keyword ?? "",
                        PostalCode = createAdPostInfo.PostalCode ?? "",
                        AdTitle = createAdPostInfo.AdTitle ?? "",
                        Description = createAdPostInfo.Description ?? "",
                        ImagePath = createAdPostInfo.ImagePath ?? "",
                        Price = createAdPostInfo.Price ?? "",
                        PhoneNumber = createAdPostInfo.PhoneNumber ?? "",
                        adId = adpostresponseHandler.Adid ?? "",
                        PostedUrl = adpostresponseHandler.postedurl ?? "",

                    });
                }

                //Added data to the Account table
                DbAccountService.Add(new AdPostData
                {
                    ActivityType = ActivityType.ToString(),
                    InteractionTime = DateTimeUtilities.GetEpochTime(),
                    Keyword = createAdPostInfo.Keyword ?? "",
                    PostalCode = createAdPostInfo.PostalCode ?? "",
                    AdTitle = createAdPostInfo.AdTitle ?? "",
                    Description = createAdPostInfo.Description ?? "",
                    ImagePath = createAdPostInfo.ImagePath ?? "",
                    Price = createAdPostInfo.Price ?? "",
                    PhoneNumber = createAdPostInfo.PhoneNumber ?? "",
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
