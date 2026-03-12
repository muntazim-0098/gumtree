using GumtreeAUSCore.AusFactories;
using GumtreeAUSCore.AusLibrary.BrowserManager;
using GumtreeAUSCore.AusLibrary.DAL;
using GumtreeAUSCore.AusModel;
using GumtreeAUSCore.AusRequest;
using GumtreeDominatorCore;
using GumtreeDominatorCore.BusinessLogic.Scraper;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Interfaces;
using GumtreeDominatorCore.LogHelper;
using GumtreeDominatorCore.Models;
using GumtreeDominatorCore.Process;
using GumtreeDominatorCore.Process.JobLimits;
using GumtreeDominatorCore.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeAUSCore.AusLibrary
{
  
    public interface IAusJobProcess : IJobProcess
    {
        AusModel.ModuleSetting ModuleSetting { get; }

        JobProcessResult FinalProcess(ScrapeResultNew ScrapedResult);
        bool checkJobCompleted();
    }

    public abstract class AusJobProcessInteracted<T> : AusJobProcess where T : class, new()
    {
        private readonly IExecutionLimitsManager _executionLimitsManager;
        protected IAusBrowserManager _browserManager;

        protected AusJobProcessInteracted(IProcessScopeModel processScopeModel,
            IDbAccountServiceScoped _accountService,
            IDbGlobalService _dbGlobalService, IExecutionLimitsManager executionLimitsManager,
            IAusQueryScraperFactory queryScraperFactory, IAusHttpHelper _httpHelper,
            IAusLoginProcess _ausLoginProcess) : base(processScopeModel, _accountService, _dbGlobalService,
            queryScraperFactory, _ausLoginProcess, _httpHelper)
        {
            _executionLimitsManager = executionLimitsManager;
            _browserManager = _ausLoginProcess._browser;
            _ausLoginProcess._browser.CancellationToken = JobCancellationTokenSource.Token;
        }

        public override ReachedLimitInfo CheckLimit()
        {
            return _executionLimitsManager.CheckIfLimitreached<T>(Id, SocialNetworks.AUS,
                ActivityType);
        }
    }

    public class AusJobProcess : JobProcess, IAusJobProcess
    {
        protected readonly DbCampaignService CampaignService;
        protected readonly IDbAccountServiceScoped DbAccountService;
        protected readonly IDbGlobalService DbglobalService;
        protected readonly IHttpHelper _httpHelper;
        private readonly IAusLoginProcess _loginProcess;

        public AusJobProcess(IProcessScopeModel processScopeModel, IDbAccountServiceScoped _accountService,
            IDbGlobalService _dbGlobalService, IQueryScraperFactory queryScraperFactory,
            IAusLoginProcess _tumblrLoginProcess, IAusHttpHelper httpHelper)
            : base(processScopeModel, queryScraperFactory, httpHelper)
        {
            ModuleSetting = processScopeModel.GetActivitySettingsAs<AusModel.ModuleSetting>();
            CampaignService = new DbCampaignService(processScopeModel.CampaignId);
            DbAccountService = _accountService;
            DbglobalService = _dbGlobalService;
            _loginProcess = _tumblrLoginProcess;
            _httpHelper = httpHelper;
        }

        public bool AddedToDb { get; set; }
        public AccountModel AccountModel { get; set; }
        public AusModel.ModuleSetting ModuleSetting { get; set; }

        public override ReachedLimitInfo CheckLimit()
        {
            throw new NotImplementedException();
        }

        public bool checkJobCompleted()
        {
            if (CheckJobProcessLimitsReached())
            {
                GlobusLogHelper.log.Info(Log.JobCompleted, GumtreeAccountModel.AccountBaseModel.AccountNetwork,
                    GumtreeAccountModel.UserName, ActivityType);
                return true;
            }

            return false;
        }

        /// <summary>
        ///     Logs in to Tumblr and scrape its feed (RunScraper)
        /// </summary>
        protected override bool Login()
        {
            return LoginBase(_loginProcess);
        }

        protected override bool CloseAutomationBrowser()
        {
            try
            {
                if (GumtreeAccountModel.IsRunProcessThroughBrowser)
                    _loginProcess._browser.CloseBrowser(GumtreeAccountModel);
            }
            catch (Exception ex)
            {
                ex.DebugLog();
            }

            return true;
        }

        public override JobProcessResult PostScrapeProcess(ScrapeResultNew scrapeResult)
        {
            var jobProcessResult = PostScrapeProcess(scrapeResult);
            jobProcessResult.IsProcessCompleted = CheckJobProcessLimitsReached();

            try
            {
                JobCancellationTokenSource.Token.ThrowIfCancellationRequested();

                if (jobProcessResult.IsProcessCompleted)
                {
                    StartOtherConfiguration(scrapeResult);
                    GlobusLogHelper.log.Info(Log.JobCompleted, GumtreeAccountModel.AccountBaseModel.AccountNetwork,
                        GumtreeAccountModel.UserName, ActivityType);
                }
            }
            catch (OperationCanceledException)
            {
                throw new OperationCanceledException("Operation Cancelled!");
            }

            return jobProcessResult;
        }
    }
}
