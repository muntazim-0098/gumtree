using CommonServiceLocator;
using GumtreeAUSCore.AusLibrary.BrowserManager;
using GumtreeAUSCore.AusLibrary.DAL;
using GumtreeDominatorCore;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.FileManagers;
using GumtreeDominatorCore.Interfaces;
using GumtreeDominatorCore.LogHelper;
using GumtreeDominatorCore.Models;
using GumtreeDominatorCore.Process;
using GumtreeDominatorCore.Utility;
using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using Unity;

namespace GumtreeAUSCore.AusLibrary.Processor
{

    public abstract class BaseAusProcessor
    {
        protected readonly IBrowserManager _browser;
        private readonly IDbCampaignService _campaignService;
        private readonly IDbAccountService _dbAccountService;
        protected TemplateModel TemplateModel;
        protected ITemplatesFileManager TemplatesFileManager;
        private readonly IProcessScopeModel _processScopeModel;
        protected readonly IAusJobProcess JobProcess;
        protected readonly IAusFunct AusFunct;

        protected BaseAusProcessor(IProcessScopeModel processScopeModel, IAusJobProcess jobProcess,
            IDbAccountService dbAccountService,
            IDbCampaignService campaignService, IAusFunct ausFunct)
        {
            JobProcess = jobProcess;
            //jobProcess.
            _dbAccountService = dbAccountService;
            _campaignService = campaignService;
            AusFunct = ausFunct;
            ModuleSetting = JobProcess.ModuleSetting;
            TemplatesFileManager = ServiceLocator.Current.GetInstance<ITemplatesFileManager>();
            if (!string.IsNullOrEmpty(JobProcess?.TemplateId))
                TemplateModel = TemplatesFileManager.GetTemplateById(JobProcess.TemplateId);
            _processScopeModel = processScopeModel;
            var scope = ServiceLocator.Current.GetInstance<IAccountScopeFactory>();
            _browser = scope[JobProcess.AccountId].Resolve<IAusBrowserManager>();
            //PostScraperModel = processScopeModel.GetActivitySettingsAs<PostScraperModel>();
            CampaignDetails = processScopeModel.CampaignDetails;
        }

        public AusModel.ModuleSetting ModuleSetting { get; set; }
        

        public CampaignDetails CampaignId { get; set; }

        public static ConcurrentDictionary<string, object> LockObjects { get; } =
            new ConcurrentDictionary<string, object>();

        public ActivityType ActivityType => JobProcess.ActivityType;
        public CampaignDetails CampaignDetails { get; set; } = new CampaignDetails();

        public void Start(QueryInfo queryInfo)
        {
            JobProcess.JobCancellationTokenSource.Token.ThrowIfCancellationRequested();
            var jobProcessResult = new JobProcessResult();
            if(JobProcess.ActivityType!=ActivityType.AdPosts)
                GlobusLogHelper.log.Info(Log.CustomMessage,
                    JobProcess.GumtreeAccountModel.AccountBaseModel.AccountNetwork,
                    JobProcess.GumtreeAccountModel.UserName, JobProcess.ActivityType,
                    $"Searching for {queryInfo.QueryType} {queryInfo.QueryValue}");
            while (!jobProcessResult.IsProcessCompleted && !jobProcessResult.HasNoResult)
            {
                JobProcess.JobCancellationTokenSource.Token.ThrowIfCancellationRequested();
                Process(queryInfo, ref jobProcessResult);
            }
        }

        

        protected abstract void Process(QueryInfo queryInfo, ref JobProcessResult jobProcessResult);

        /// <summary>
        ///     Perform ations on the Post of Unique Users
        /// </summary>
        /// <param name="jobProcessResult"></param>
        /// <param name="username"></param>
        /// <param name="activityType"></param>
        /// <returns></returns>
        protected bool CheckUserUniqueNess(JobProcessResult jobProcessResult, string username,
            ActivityType activityType)
        {
            //var moduleConfiguration = JobProcess.DominatorAccountModel.ActivityManager.LstModuleConfiguration.FirstOrDefault(x =>
            //    x.ActivityType == activityType);
            var jobActivityConfigurationManager =
                ServiceLocator.Current.GetInstance<IJobActivityConfigurationManager>();
            var moduleConfiguration =
                jobActivityConfigurationManager[JobProcess.GumtreeAccountModel.AccountId, ActivityType];

            if (moduleConfiguration != null && moduleConfiguration.IsTemplateMadeByCampaignMode)
            {
                var campaignInteractionDetails =
                    ServiceLocator.Current.GetInstance<ICampaignInteractionDetails>();

                if (JobProcess.ModuleSetting.IschkUniqueUserForCampaign)
                    try
                    {
                        campaignInteractionDetails.AddInteractedData(SocialNetworks.AUS,
                            $"{CampaignDetails.CampaignId}", username);
                    }
                    catch (Exception)
                    {
                        jobProcessResult.IsProcessSuceessfull = false;
                        return false;
                    }
            }

            //if (JobProcess.ModuleSetting.IschkUniqueUserForAccount)
            //{

            //    try
            //    {
            //        if (_dbAccountService.GetInteractedUserName(ActivityType, username).Count > 0) return false;
            //    }
            //    catch (Exception ex)
            //    {
            //        return true;
            //    }
            //}
            return true;
        }

        /// <summary>
        ///     Apply campaign settings and fiter and Process the data
        /// </summary>
        /// <param name="queryInfo"></param>
        /// <param name="postPermalink"></param>
        /// <param name="campaignDetails"></param>
        /// <returns></returns>
        protected bool ApplyCampaignLevelSettings(QueryInfo queryInfo, string postPermalink)
        {
            if (CampaignDetails == null) return true;
            try
            {
                // JobProcess.AddedToDb = false;
                // bool addedToDb = false;

                #region like From Random Percentage Of Accounts

                if (JobProcess.ModuleSetting.IsPerformActionFromRandomPercentageOfAccounts)
                {
                    var lockObject = LockObjects.GetOrAdd("Lock1" + postPermalink, new object());
                    lock (lockObject)
                    {
                        JobProcess.JobCancellationTokenSource.Token.ThrowIfCancellationRequested();

                        try
                        {
                            decimal count = CampaignDetails.SelectedAccountList.Count;
                            var randomMaxAccountToPerform = (int)Math.Round(
                                count * JobProcess.ModuleSetting.PerformActionFromRandomPercentage.GetRandom() / 100);
                            //var numberOfAccountsAlreadyPerformedAction =
                            //    _campaignService.GetCountOfInteractionForSpecificPost(ActivityType, postPermalink);

                            // if (randomMaxAccountToPerform <= numberOfAccountsAlreadyPerformedAction) return false;
                            //AddPendingActivityValueToDb(queryInfo, postPermalink);
                            //  JobProcess.AddedToDb = true;
                        }
                        catch (AggregateException ae)
                        {
                            foreach (var e in ae.InnerExceptions)
                                if (e is TaskCanceledException || e is OperationCanceledException)
                                    throw new OperationCanceledException(@"Cancellation Requested !");
                                else
                                    e.DebugLog(e.StackTrace + e.Message);
                        }
                        catch (Exception ex)
                        {
                            ex.DebugLog();
                        }
                    }
                }

                #endregion

               
            }
            catch (OperationCanceledException)
            {
                throw new OperationCanceledException(@"Cancellation Requested !");
            }
            catch (AggregateException ae)
            {
                foreach (var e in ae.InnerExceptions)
                    if (e is TaskCanceledException || e is OperationCanceledException)
                        throw new OperationCanceledException(@"Cancellation Requested !");
                    else
                        e.DebugLog(e.StackTrace + e.Message);
            }
            catch (Exception ex)
            {
                ex.DebugLog();
            }

            return true;
        }


        

       
    }
}
