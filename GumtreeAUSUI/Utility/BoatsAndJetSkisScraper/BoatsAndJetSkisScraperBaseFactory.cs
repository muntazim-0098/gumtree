using GumtreeAUSCore.AusFactories;
using GumtreeAUSCore.AusUtility;
using GumtreeAUSCore.Interface;
using GumtreeDominatorCore.Enums;

namespace GumtreeAUSUI.Utility.BoatsAndJetSkisScraper
{

    public class BoatsAndJetSkisScraperBaseFactory : IAusBaseFactory
    {
        public IAusUtilityFactory AusUtilityFactory()
        {
            var utilityFactory = new AusUtilityFactory();

            var builder = new AusBaseFactoryBuilder(utilityFactory)
                .AddModuleName(ActivityType.BoatsAndJetSkisScraper)
                .AddReportFactory(new BoatsAndJetSkisScraperReport())
                .AddViewCampaignFactory(new BoatsAndJetSkisScraperViewCampaign());

            return builder.AusUtilityFactory;
        }
    }
}
