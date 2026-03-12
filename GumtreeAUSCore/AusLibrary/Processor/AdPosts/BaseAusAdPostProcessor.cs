using GumtreeAUSCore.AusLibrary.DAL;
using GumtreeAUSCore.AusModel;
using GumtreeDominatorCore.Models;
using GumtreeDominatorCore.Models.AusModel;
using GumtreeDominatorCore.Process;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeAUSCore.AusLibrary.Processor.AdPosts
{
    
    public class BaseAusAdPostProcessor : BaseAusProcessor, IQueryProcessor
    {
        public static readonly object Lock = new object();
        public static Queue<AusCreateAdPostInfo> QueueadPost = new Queue<AusCreateAdPostInfo>();

        public BaseAusAdPostProcessor(IProcessScopeModel processScopeModel,
            IAusJobProcess jobProcess, IDbAccountServiceScoped dbAccountService, IDbGlobalService globalService,
            IDbCampaignService campaignService, IAusFunct AusFunct) : base(processScopeModel, jobProcess,
            dbAccountService, campaignService, AusFunct)
        {

        }


        protected override void Process(QueryInfo queryInfo, ref JobProcessResult jobProcessResult)
        {
            try
            {
                queryInfo.QueryType = "AdPosts";
                var createAdModel = JsonConvert.DeserializeObject<AusAdPostsModel>(TemplateModel.ActivitySettings);
                var adsDetails = createAdModel.ObsAusCreateAdPostInfo;
                AddToQueue(adsDetails);

                lock (Lock)
                {
                    while (QueueadPost.Count > 0)
                    {
                        var lstcreateAdPostInfo = RetriveFromQueue();
                        StartFinalProcess(ref jobProcessResult, lstcreateAdPostInfo, queryInfo);
                    }
                }
                if (QueueadPost.Count <= 0)
                {
                    jobProcessResult.IsProcessCompleted = true;

                }
            }
            catch (Exception e)
            {

            }


        }

        public void StartFinalProcess(ref JobProcessResult jobProcessResult, AusCreateAdPostInfo createAdPostInfo, QueryInfo queryInfo)
        {
            JobProcess.JobCancellationTokenSource.Token.ThrowIfCancellationRequested();
            jobProcessResult = JobProcess.FinalProcess(new ScrapeResultNew
            {
                ResPost = createAdPostInfo,
                QueryInfo = queryInfo
            });
        }

        private AusCreateAdPostInfo RetriveFromQueue()
        {
            AusCreateAdPostInfo createAdPostInfo = null;
            try
            {
                lock (Lock)
                {
                    createAdPostInfo = QueueadPost.Dequeue();
                }
            }
            catch (Exception)
            {
                // ignored
            }

            return createAdPostInfo;
        }

        private void AddToQueue(ObservableCollection<AusCreateAdPostInfo> adsDetails)
        {
            try
            {
                lock (Lock)
                {
                    if (QueueadPost.Count > 0)
                        return;

                    foreach (var item in adsDetails)
                    {
                        QueueadPost.Enqueue(item);
                    }
                }
            }
            catch (Exception)
            {
                // ignored
            }
        }
    }
}
