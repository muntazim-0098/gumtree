using GumtreeAUSCore.AusLibrary;
using GumtreeDominatorCore.BusinessLogic.Scraper;
using GumtreeDominatorCore.Process;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity;

namespace GumtreeAUSCore.AusFactories
{
   
    public interface IAusQueryScraperFactory : IQueryScraperFactory
    {
    }

    public class AusQueryScraperFactory : IAusQueryScraperFactory
    {
        private readonly IUnityContainer _unityContainer;

        public AusQueryScraperFactory(IUnityContainer unityContainer)
        {
            _unityContainer = unityContainer;
        }

        /// <summary>
        ///     Assigns JobProcess objects to tumblrjobprocess object
        ///     and initializes objects
        /// </summary>
        /// <param name="jobProcess"></param>
        /// <returns></returns>
        public QueryScraper Create(JobProcess jobProcess)
        {
            var AusScraper = _unityContainer.Resolve<IAusScraperActionTables>();

            return new AusQueryScraper((AusJobProcess)jobProcess, AusScraper.ScrapeWithQueriesActionTable,
                AusScraper.ScrapeWithoutQueriesActionTable);
        }
    }
}
