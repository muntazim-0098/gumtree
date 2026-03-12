using GumtreeDominatorCore.BusinessLogic.Scraper;
using GumtreeDominatorCore.Process;
using GumtreeUKCore.UKLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity;

namespace GumtreeUKCore.UKFactories
{
   
    public interface IUkQueryScraperFactory : IQueryScraperFactory
    {
    }

    public class UkQueryScraperFactory : IUkQueryScraperFactory
    {
        private readonly IUnityContainer _unityContainer;

        public UkQueryScraperFactory(IUnityContainer unityContainer)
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
            var UkScraper = _unityContainer.Resolve<IUkScraperActionTables>();

            return new UkQueryScraper((UkJobProcess)jobProcess, UkScraper.ScrapeWithQueriesActionTable,
                UkScraper.ScrapeWithoutQueriesActionTable);
        }
    }
}
