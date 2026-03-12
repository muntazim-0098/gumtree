using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Interfaces;
using GumtreeDominatorCore.Models;
using GumtreeDominatorUIUtility.IoC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity;
using Unity.Resolution;

namespace GumtreeAUSUI.IoC
{
    
    public class AusDominatorModule : ISocialNetworkModule
    {
        private readonly IUnityContainer _unityContainer;

        public AusDominatorModule(IUnityContainer unityContainer)
        {
            _unityContainer = unityContainer;
        }

        public SocialNetworks Network => SocialNetworks.AUS;

        public INetworkCollectionFactory GetNetworkCollectionFactory(
            AccessorStrategies strategies)
        {
            return _unityContainer.Resolve<INetworkCollectionFactory>(Network.ToString(),
                new ParameterOverride("strategies", strategies));
        }


    }
}
