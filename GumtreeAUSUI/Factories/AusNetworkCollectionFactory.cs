using GumtreeAUSCore.AusFactories;
using GumtreeAUSUI.AusCoreLibrary;
using GumtreeDominatorCore.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeAUSUI.Factories
{
    public class AusNetworkCollectionFactory : INetworkCollectionFactory
    {
        public INetworkCoreFactory GetNetworkCoreFactory()
        {
            var ausNetworkCoreFactory = new AusNetworkCoreFactory();
            var ausCoreBuilder = AusCoreBuilder.Instance(ausNetworkCoreFactory);
            return ausCoreBuilder.GetAusCoreObjects();
        }
    }
}
