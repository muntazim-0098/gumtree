using GumtreeDominatorCore.BusinessLogic.Scheduler;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Models;
using GumtreeDominatorCore.Process;
using GumtreeUKCore.UKLibrary;
using GumtreeUKCore.UKLibrary.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity;

namespace GumtreeUKCore.UKFactories
{
    public class UkJobProcessFactory : IJobProcessFactory
    {
        private readonly IProcessScopeModel _processScopeModel;
        private readonly IUnityContainer _unityContainer;

        public UkJobProcessFactory(IUnityContainer unityContainer, IProcessScopeModel processScopeModel)
        {
            _unityContainer = unityContainer;
            _processScopeModel = processScopeModel;
        }

        public IJobProcess Create(string account, string template, TimingRange currentJobTimeRange, string module,
            SocialNetworks networks)
        {
            if (networks != SocialNetworks.UK)
                return null;

            _unityContainer.RegisterInstance<IDbCampaignService>(new DbCampaignService(_processScopeModel.CampaignId));

            var jp = _unityContainer.Resolve<IJobProcess>($"{SocialNetworks.UK}{module}");
            _unityContainer.RegisterInstance((IUkJobProcess)jp);

            return jp;
        }
    }
}
