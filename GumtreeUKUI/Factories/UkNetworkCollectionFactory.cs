using GumtreeDominatorCore.Interfaces;
using GumtreeUKCore.UKFactories;
using GumtreeUKUI.UkCoreLibrary;

namespace GumtreeUKUI.Factories
{
    public class UkNetworkCollectionFactory : INetworkCollectionFactory
    {
        public INetworkCoreFactory GetNetworkCoreFactory()
        {
            var ukNetworkCoreFactory = new UkNetworkCoreFactory();
            var ukCoreBuilder = UkCoreBuilder.Instance(ukNetworkCoreFactory);
            return ukCoreBuilder.GetUkCoreObjects();
        }
    }
}
