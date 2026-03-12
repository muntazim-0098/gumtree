using GumtreeAUSCore.AusFactories;
using GumtreeAUSCore.AusUtility;
using GumtreeAUSCore.Interface;
using GumtreeDominatorCore.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeAUSUI.Utility.BooksMusicsAndGamesScraper
{
   
    public class BooksMusicsAndGamesScraperBaseFactory : IAusBaseFactory
    {
        public IAusUtilityFactory AusUtilityFactory()
        {
            var utilityFactory = new AusUtilityFactory();

            var builder = new AusBaseFactoryBuilder(utilityFactory)
                .AddModuleName(ActivityType.BooksMusicsAndGamesScraper)
                .AddReportFactory(new BooksMusicsAndGamesScraperReport())
                .AddViewCampaignFactory(new BooksMusicsAndGamesScraperViewCampaign());

            return builder.AusUtilityFactory;
        }
    }
}
