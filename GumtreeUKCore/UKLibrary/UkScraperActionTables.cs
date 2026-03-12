using GumtreeDominatorCore.BusinessLogic.Scraper;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Enums.UkQuery;
using GumtreeDominatorCore.Models;
using GumtreeDominatorCore.Utility;
using GumtreeUKCore.UKLibrary.Processors;
using GumtreeUKCore.UKLibrary.Processors.AdPosts;
using GumtreeUKCore.UKLibrary.Processors.Data;
using GumtreeUKCore.UKLibrary.Processors.PropertyProcessor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity;

namespace GumtreeUKCore.UKLibrary
{   

    public class UkQueryScraper : QueryScraper
    {
        public UkQueryScraper(UkJobProcess jobprocess,
            Dictionary<string, Action<QueryInfo>> scrapeWithQueriesActionTable,
            Dictionary<string, Action> scrapeWithoutQueriesActionTable)
            : base(jobprocess, scrapeWithQueriesActionTable, scrapeWithoutQueriesActionTable)
        {
        }
    }

    public interface IUkScraperActionTables : IScraperActionTables
    {
        Dictionary<string, Action<QueryInfo>> ScrapeWithQueriesActionTable { get; set; }
        Dictionary<string, Action> ScrapeWithoutQueriesActionTable { get; set; }
    }

    /// <summary>
    ///     Jobs for each module starts and scrape feeds (RunScraper)
    /// </summary>
    public class UkScraperActionTables : IUkScraperActionTables
    {
        #region Fields

        private readonly IUkJobProcess _jobProcess;

        #endregion


        public UkScraperActionTables(IUkJobProcess jobProcess, IUnityContainer unityContainer)
        {
            _unityContainer = unityContainer;
            GumtreeAccountModel = jobProcess.GumtreeAccountModel;
            GumtreeAccountModel.Token.ThrowIfCancellationRequested();

            ScrapeWithQueriesActionTable = new Dictionary<string, Action<QueryInfo>>
            {
                {
                    $"{ActivityType.CarScraper}{EnumUtility.GetQueryFromEnum(UkQuery.SearchByUrl)}",
                    StartProcessToScrapeWithUrl
                },
                {
                    $"{ActivityType.SaleScraper}{EnumUtility.GetQueryFromEnum(UkQuery.SearchByUrl)}",
                    StartProcessToScrapeWithUrl
                },                
                {
                    $"{ActivityType.PropertyScraper}{EnumUtility.GetQueryFromEnum(UkQuery.SearchByUrl)}",
                    StartProcessToScrapeWithUrl
                },
                {
                    $"{ActivityType.JobsScraper}{EnumUtility.GetQueryFromEnum(UkQuery.SearchByUrl)}",
                    StartProcessToScrapeWithUrl
                },
                {
                    $"{ActivityType.ServicesScraper}{EnumUtility.GetQueryFromEnum(UkQuery.SearchByUrl)}",
                    StartProcessToScrapeWithUrl
                },
                {
                    $"{ActivityType.CommunityScraper}{EnumUtility.GetQueryFromEnum(UkQuery.SearchByUrl)}",
                    StartProcessToScrapeWithUrl
                },
                {
                    $"{ActivityType.PetsScraper}{EnumUtility.GetQueryFromEnum(UkQuery.SearchByUrl)}",
                    StartProcessToScrapeWithUrl
                },
                {
                    $"{ActivityType.DataScraper}{EnumUtility.GetQueryFromEnum(UkQuery.SearchByUrl)}",
                    StartProcessToScrapeWithUrl
                },
                {
                    $"{ActivityType.PropertyScraper}{EnumUtility.GetQueryFromEnum(UkQuery.PropertyForSale)}",
                    StartProcessToScrapeWithPropertyForSale
                },
                {
                    $"{ActivityType.PropertyScraper}{EnumUtility.GetQueryFromEnum(UkQuery.PropertyToRent)}",
                    StartProcessToScrapeWithPropertyToRent
                },
            };


            ScrapeWithoutQueriesActionTable = new Dictionary<string, Action>
            {               
                
                {$"{ActivityType.AdPosts}", StarProcessForAdPost}
            };
        }

       

        private void StartProcessToScrapeWithUrl(QueryInfo queryInfo)
        {
            IQueryProcessor processor = _unityContainer.Resolve<DataProcessor>();
            processor.Start(queryInfo);
            
        }
        private void StartProcessToScrapeWithPropertyForSale(QueryInfo queryInfo)
        {
            IQueryProcessor processor = _unityContainer.Resolve<PropertyForSaleProcessor>();
            processor.Start(queryInfo);
          
        }
        private void StartProcessToScrapeWithPropertyToRent(QueryInfo queryInfo)
        {
            IQueryProcessor processor = _unityContainer.Resolve<PropertyToRentProcessor>();
            processor.Start(queryInfo);
            
        }
        private void StarProcessForAdPost()
        {
            IQueryProcessor processor = _unityContainer.Resolve<BaseAdPostProcessor>();
            processor.Start(QueryInfo.NoQuery);
        }
        #region Global properties

        private GumtreeAccountModel GumtreeAccountModel { get; }

        public Dictionary<string, Action<QueryInfo>> ScrapeWithQueriesActionTable { get; set; }

        public Dictionary<string, Action> ScrapeWithoutQueriesActionTable { get; set; }

        private readonly IUnityContainer _unityContainer;

        #endregion
    }

}
