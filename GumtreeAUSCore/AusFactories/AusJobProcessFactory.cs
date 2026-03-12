using GumtreeAUSCore.AusLibrary;
using GumtreeAUSCore.AusLibrary.DAL;
using GumtreeDominatorCore.BusinessLogic.Scheduler;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Models;
using GumtreeDominatorCore.Process;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity;

namespace GumtreeAUSCore.AusFactories
{
   
    public class AusJobProcessFactory : IJobProcessFactory
    {
        private readonly IProcessScopeModel _processScopeModel;
        private readonly IUnityContainer _unityContainer;

        public AusJobProcessFactory(IUnityContainer unityContainer, IProcessScopeModel processScopeModel)
        {
            _unityContainer = unityContainer;
            _processScopeModel = processScopeModel;
        }

        public IJobProcess Create(string account, string template, TimingRange currentJobTimeRange, string module,
            SocialNetworks networks)
        {
            if (networks != SocialNetworks.AUS)
                return null;

            _unityContainer.RegisterInstance<IDbCampaignService>(new DbCampaignService(_processScopeModel.CampaignId));

            var jp = _unityContainer.Resolve<IJobProcess>($"{SocialNetworks.AUS}{module}");
            _unityContainer.RegisterInstance((IAusJobProcess)jp);

            return jp;
        }
    }
}
