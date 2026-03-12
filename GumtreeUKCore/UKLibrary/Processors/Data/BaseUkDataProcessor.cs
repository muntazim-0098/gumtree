using GumtreeDominatorCore;
using GumtreeDominatorCore.Annotations;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.LogHelper;
using GumtreeDominatorCore.Models;
using GumtreeDominatorCore.Process;
using GumtreeDominatorCore.Utility;
using GumtreeUKCore.UKLibrary.DAL;
using GumtreeUKCore.UKModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeUKCore.UKLibrary.Processors.Data
{
    public abstract class BaseUkDataProcessor : BaseUkProcessor
    {
        protected readonly IDbAccountService _dbAccountService;
        protected readonly IProcessScopeModel _processScopeModel;
        protected readonly IDbGlobalService DbGlobalService;


        protected BaseUkDataProcessor(IProcessScopeModel processScopeModel, IUkJobProcess jobProcess,
            IDbAccountServiceScoped dbAccountService, IDbGlobalService globalService,
            IDbCampaignService campaignService, IUkFunct ukFunct) :
            base(processScopeModel, jobProcess, dbAccountService, campaignService, ukFunct)
        {
            _processScopeModel = processScopeModel;
            _dbAccountService = dbAccountService;
            DbGlobalService = globalService;
        }

        public new ActivityType ActivityType => JobProcess.ActivityType;

        public void FilterData(QueryInfo queryInfo, ref JobProcessResult jobProcessResult, UkData user)
        {
            try
            {
                JobProcess.JobCancellationTokenSource.Token.ThrowIfCancellationRequested();
                var alreadyUsed = _dbAccountService.GetInteractedData(base.ActivityType);
                var lstUserName = alreadyUsed.Select(x => x.Url).ToList();
                if (lstUserName.Contains(user.Url)) return;
                SendToPerformActivity(ref jobProcessResult, user, queryInfo);
            }
            catch (Exception ex)
            {
                ex.DebugLog();
            }
        }

        public void FilterAndStartFinalProcess(QueryInfo queryInfo, ref JobProcessResult jobProcessResult,
            List<UkData> lstukUsers)
        {
            var count = lstukUsers.Count;
            FilterUser(lstukUsers);
            if(count-lstukUsers.Count>0)
            GlobusLogHelper.log.Info(Log.FilterApplied,
                JobProcess.GumtreeAccountModel.AccountBaseModel.AccountNetwork,
                JobProcess.GumtreeAccountModel.AccountBaseModel.UserName, ((BaseUkProcessor)this).ActivityType,
                count - lstukUsers.Count);
            foreach (var user in lstukUsers)
            {
                JobProcess.JobCancellationTokenSource.Token.ThrowIfCancellationRequested();
                if (!CheckUserUniqueNess(jobProcessResult, user.Url, base.ActivityType)) continue;
                FilterData(queryInfo, ref jobProcessResult, user);
            }
        }

        protected List<UkData> FilterUser(List<UkData> list)
        {
            try
            {
                
                return list;
            }
            catch (Exception ex)
            {
                ex.DebugLog();
                return list;
            }
        }

        

        public void SendToPerformActivity([NotNull] ref JobProcessResult jobProcessResult, UkData tumblrUser,
            QueryInfo queryInfo)
        {
            if (jobProcessResult == null) throw new ArgumentNullException(nameof(jobProcessResult));
            jobProcessResult = JobProcess.FinalProcess(new UkScrapeResult
            {
                ResultData = tumblrUser,
                QueryInfo = queryInfo
            });
        }
    }
}
