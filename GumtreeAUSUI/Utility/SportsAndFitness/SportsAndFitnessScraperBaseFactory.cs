using GumtreeAUSCore.AusFactories;
using GumtreeAUSCore.AusUtility;
using GumtreeAUSCore.Interface;
using GumtreeDominatorCore.Enums;

namespace GumtreeAUSUI.Utility.SportsAndFitness
{
  
    public class SportsAndFitnessScraperBaseFactory : IAusBaseFactory
    {
        public IAusUtilityFactory AusUtilityFactory()
        {
            var utilityFactory = new AusUtilityFactory();

            var builder = new AusBaseFactoryBuilder(utilityFactory)
                .AddModuleName(ActivityType.SportsAndFitnessScraper)
                .AddReportFactory(new SportsAndFitnessScraperReport())
                .AddViewCampaignFactory(new SportsAndFitnessScraperViewCampaign());

            return builder.AusUtilityFactory;
        }
    }
}
