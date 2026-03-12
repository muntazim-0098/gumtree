using GumtreeAUSCore.AusLibrary.DAL;
using GumtreeAUSCore.AusModel;
using GumtreeDominatorCore;
using GumtreeDominatorCore.Annotations;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.LogHelper;
using GumtreeDominatorCore.Models;
using GumtreeDominatorCore.Process;
using GumtreeDominatorCore.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeAUSCore.AusLibrary.Processor.HomeAndGarden
{
    
    public abstract class BaseAusHomeAndGardenProcessor : BaseAusProcessor
    {
        protected readonly IDbAccountService _dbAccountService;
        protected readonly IProcessScopeModel _processScopeModel;
        protected readonly IDbGlobalService DbGlobalService;


        protected BaseAusHomeAndGardenProcessor(IProcessScopeModel processScopeModel, IAusJobProcess jobProcess,
            IDbAccountServiceScoped dbAccountService, IDbGlobalService globalService,
            IDbCampaignService campaignService, IAusFunct ausFunct) :
            base(processScopeModel, jobProcess, dbAccountService, campaignService, ausFunct)
        {
            _processScopeModel = processScopeModel;
            _dbAccountService = dbAccountService;
            DbGlobalService = globalService;
        }

        public new ActivityType ActivityType => JobProcess.ActivityType;

        public void FilterData(QueryInfo queryInfo, ref JobProcessResult jobProcessResult, AusData user)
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
            List<AusData> lstausUsers)
        {
            var count = lstausUsers.Count;
            FilterUser(lstausUsers);
            //GlobusLogHelper.log.Info(Log.FilterApplied,
            //    JobProcess.GumtreeAccountModel.AccountBaseModel.AccountNetwork,
            //    JobProcess.GumtreeAccountModel.AccountBaseModel.UserName, ((BaseAusProcessor)this).ActivityType,
            //    count - lstausUsers.Count);
            foreach (var user in lstausUsers)
            {
                JobProcess.JobCancellationTokenSource.Token.ThrowIfCancellationRequested();
                if (!CheckUserUniqueNess(jobProcessResult, user.Url, base.ActivityType)) continue;
                FilterData(queryInfo, ref jobProcessResult, user);
            }
        }

        protected List<AusData> FilterUser(List<AusData> list)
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



        public void SendToPerformActivity([NotNull] ref JobProcessResult jobProcessResult, AusData ausUser,
            QueryInfo queryInfo)
        {
            if (jobProcessResult == null) throw new ArgumentNullException(nameof(jobProcessResult));
            jobProcessResult = JobProcess.FinalProcess(new AusScrapeResult
            {
                ResultData = ausUser,
                QueryInfo = queryInfo
            });
        }
    }
}
