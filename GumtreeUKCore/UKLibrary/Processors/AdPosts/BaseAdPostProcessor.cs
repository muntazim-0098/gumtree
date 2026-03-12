using GumtreeDominatorCore;
using GumtreeDominatorCore.Annotations;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.LogHelper;
using GumtreeDominatorCore.Models;
using GumtreeDominatorCore.Models.Ukmodel;
using GumtreeDominatorCore.Process;
using GumtreeDominatorCore.Utility;
using GumtreeUKCore.UKLibrary.BrowserManager;
using GumtreeUKCore.UKLibrary.DAL;
using GumtreeUKCore.UKModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeUKCore.UKLibrary.Processors.AdPosts
{
    
    public  class BaseAdPostProcessor : BaseUkProcessor, IQueryProcessor
    {
        public static readonly object Lock = new object();
        public static Queue<CreateAdPostInfo> QueueadPost = new Queue<CreateAdPostInfo>();

        public BaseAdPostProcessor(IProcessScopeModel processScopeModel,
            IUkJobProcess jobProcess, IDbAccountServiceScoped dbAccountService, IDbGlobalService globalService,
            IDbCampaignService campaignService, IUkFunct ukFunct) : base(processScopeModel, jobProcess,
            dbAccountService, campaignService, ukFunct)
        {

        }


        protected override void Process(QueryInfo queryInfo, ref JobProcessResult jobProcessResult)
        {
            try
            {
                queryInfo.QueryType = "AdPosts";
                var createAdModel =JsonConvert.DeserializeObject<AdPostModel>(TemplateModel.ActivitySettings);
                var adsDetails = createAdModel.ObsCreateAdPostInfo;
                AddToQueue(adsDetails);

                lock (Lock)
                {
                    while (QueueadPost.Count > 0)
                    {
                        var lstcreateAdPostInfo = RetriveFromQueue();
                        StartFinalProcess(ref jobProcessResult, lstcreateAdPostInfo, queryInfo);
                    }
                }
                if(QueueadPost.Count<=0)
                {
                    jobProcessResult.IsProcessCompleted = true;

                }
            }
            catch(Exception e)
            {
               
            }

           
        }

        public void StartFinalProcess(ref JobProcessResult jobProcessResult, CreateAdPostInfo createAdPostInfo, QueryInfo queryInfo)
        {
            JobProcess.JobCancellationTokenSource.Token.ThrowIfCancellationRequested();
            jobProcessResult = JobProcess.FinalProcess(new ScrapeResultNew
            {
                ResPost = createAdPostInfo,
                QueryInfo = queryInfo
            });
        }

        private CreateAdPostInfo RetriveFromQueue()
        {
            CreateAdPostInfo createAdPostInfo = null;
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

        private void AddToQueue(ObservableCollection<CreateAdPostInfo> adsDetails)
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
