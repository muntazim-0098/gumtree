using GumtreeAUSCore.AusLibrary.Processor;
using GumtreeAUSCore.AusLibrary.Processor.AdPosts;
using GumtreeAUSCore.AusLibrary.Processor.Antiques;
using GumtreeAUSCore.AusLibrary.Processor.BabyAndChildren;
using GumtreeAUSCore.AusLibrary.Processor.BoatsAndJetSkis;
using GumtreeAUSCore.AusLibrary.Processor.BooksMusicsAndGames;
using GumtreeAUSCore.AusLibrary.Processor.CarsProcessor;
using GumtreeAUSCore.AusLibrary.Processor.ClothingAndJewellery;
using GumtreeAUSCore.AusLibrary.Processor.Community;
using GumtreeAUSCore.AusLibrary.Processor.EletronicsAndComputer;
using GumtreeAUSCore.AusLibrary.Processor.HomeAndGarden;
using GumtreeAUSCore.AusLibrary.Processor.Jobs;
using GumtreeAUSCore.AusLibrary.Processor.Pets;
using GumtreeAUSCore.AusLibrary.Processor.RealEstate;
using GumtreeAUSCore.AusLibrary.Processor.Resumes;
using GumtreeAUSCore.AusLibrary.Processor.ServiceForHire;
using GumtreeAUSCore.AusLibrary.Processor.SportsAndFitness;
using GumtreeAUSCore.AusLibrary.Processor.Tickets;
using GumtreeDominatorCore.BusinessLogic.Scraper;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Enums.AUSQueries;
using GumtreeDominatorCore.Models;
using GumtreeDominatorCore.Utility;
using System;
using System.Collections.Generic;
using Unity;

namespace GumtreeAUSCore.AusLibrary
{

    public class AusQueryScraper : QueryScraper
    {
        public AusQueryScraper(AusJobProcess jobprocess,
            Dictionary<string, Action<QueryInfo>> scrapeWithQueriesActionTable,
            Dictionary<string, Action> scrapeWithoutQueriesActionTable)
            : base(jobprocess, scrapeWithQueriesActionTable, scrapeWithoutQueriesActionTable)
        {
        }
    }

    public interface IAusScraperActionTables : IScraperActionTables
    {
        Dictionary<string, Action<QueryInfo>> ScrapeWithQueriesActionTable { get; set; }
        Dictionary<string, Action> ScrapeWithoutQueriesActionTable { get; set; }
    }

    /// <summary>
    ///     Jobs for each module starts and scrape feeds (RunScraper)
    /// </summary>
    public class AusScraperActionTables : IAusScraperActionTables
    {
        #region Fields

        private readonly IAusJobProcess _jobProcess;

        #endregion


        public AusScraperActionTables(IAusJobProcess jobProcess, IUnityContainer unityContainer)
        {
            _unityContainer = unityContainer;
            GumtreeAccountModel = jobProcess.GumtreeAccountModel;
            GumtreeAccountModel.Token.ThrowIfCancellationRequested();
            var scrapewith = jobProcess.ActivityType;           
            ScrapeWithQueriesActionTable = new Dictionary<string, Action<QueryInfo>>();

            //for with query
            switch(scrapewith)
            {
                case ActivityType.CarScraper:
                    ScrapeWithQueriesActionTable.Add(
                         $"{scrapewith}{EnumUtility.GetQueryFromEnum(AusQuery.SearchByUrl)}",
                         StartProcessToPerformCarsScraperWithUrl);
                    break;

                case ActivityType.HomeandGardenScraper:
                    ScrapeWithQueriesActionTable.Add(
                        $"{scrapewith}{EnumUtility.GetQueryFromEnum(AusQuery.SearchByUrl)}",
                        StartProcessToPerformHomeAndGardenScraperWithUrl);
                    break;

                case ActivityType.JobsScraper:
                    ScrapeWithQueriesActionTable.Add(
                        $"{scrapewith}{EnumUtility.GetQueryFromEnum(AusQuery.SearchByUrl)}",
                        StartProcessToPerformJobsScraperWithUrl);
                    break;
                case ActivityType.RealEstateScraper:
                    ScrapeWithQueriesActionTable.Add(
                        $"{scrapewith}{EnumUtility.GetQueryFromEnum(AusQuery.SearchByUrl)}",
                        StartProcessToPerformRealEstateScraperWithUrl);
                    break;
                case ActivityType.ServiceForHireScraper:
                    ScrapeWithQueriesActionTable.Add(
                        $"{scrapewith}{EnumUtility.GetQueryFromEnum(AusQuery.SearchByUrl)}",
                        StartProcessToPerformServiceForHireScraperWithUrl);
                    break;
                case ActivityType.CommunityScraper:
                    ScrapeWithQueriesActionTable.Add(
                        $"{scrapewith}{EnumUtility.GetQueryFromEnum(AusQuery.SearchByUrl)}",
                        StartProcessToPerformCommunityScraperWithUrl);
                    break;
                case ActivityType.PetsScraper:
                    ScrapeWithQueriesActionTable.Add(
                        $"{scrapewith}{EnumUtility.GetQueryFromEnum(AusQuery.SearchByUrl)}",
                        StartProcessToPerformPetsScraperWithUrl);
                    break;
                case ActivityType.EletronicsAndComputerScraper:
                    ScrapeWithQueriesActionTable.Add(
                        $"{scrapewith}{EnumUtility.GetQueryFromEnum(AusQuery.SearchByUrl)}",
                        StartProcessToPerformEletronicsAndComputerWithUrl);
                    break;
                case ActivityType.ClothingAndJewelleryScraper:
                    ScrapeWithQueriesActionTable.Add(
                        $"{scrapewith}{EnumUtility.GetQueryFromEnum(AusQuery.SearchByUrl)}",
                        StartProcessToPerformClothingAndJewelleryWithUrl);
                    break;

                case ActivityType.SportsAndFitnessScraper:
                    ScrapeWithQueriesActionTable.Add(
                        $"{scrapewith}{EnumUtility.GetQueryFromEnum(AusQuery.SearchByUrl)}",
                        StartProcessToPerformSportsAndFitnessWithUrl);
                    break;

                case ActivityType.ResumesScraper:
                    ScrapeWithQueriesActionTable.Add(
                        $"{scrapewith}{EnumUtility.GetQueryFromEnum(AusQuery.SearchByUrl)}",
                        StartProcessToPerformResumesWithUrl);
                    break;

                case ActivityType.AntiquesScraper:
                    ScrapeWithQueriesActionTable.Add(
                        $"{scrapewith}{EnumUtility.GetQueryFromEnum(AusQuery.SearchByUrl)}",
                        StartProcessToPerformAntiquesWithUrl);
                    break;

                case ActivityType.BooksMusicsAndGamesScraper:
                    ScrapeWithQueriesActionTable.Add(
                        $"{scrapewith}{EnumUtility.GetQueryFromEnum(AusQuery.SearchByUrl)}",
                        StartProcessToPerformBooksMusicsAndGamesWithUrl);
                    break;

                case ActivityType.TicketsScraper:
                    ScrapeWithQueriesActionTable.Add(
                        $"{scrapewith}{EnumUtility.GetQueryFromEnum(AusQuery.SearchByUrl)}",
                        StartProcessToPerformTickesWithUrl);
                    break;

                case ActivityType.BabyAndChildrenScraper:
                    ScrapeWithQueriesActionTable.Add(
                        $"{scrapewith}{EnumUtility.GetQueryFromEnum(AusQuery.SearchByUrl)}",
                        StartProcessToPerformBabyAndChildrenWithUrl);
                    break;
                case ActivityType.BoatsAndJetSkisScraper:
                    ScrapeWithQueriesActionTable.Add(
                        $"{scrapewith}{EnumUtility.GetQueryFromEnum(AusQuery.SearchByUrl)}",
                        StartProcessToPerformBoatsAndJetSkisWithUrl);
                    break;

            }
            //for without query
            ScrapeWithoutQueriesActionTable = new Dictionary<string, Action>();
            switch(scrapewith)
            {
                case ActivityType.AdPosts:
                    ScrapeWithoutQueriesActionTable.Add( $"{ActivityType.AdPosts}", StartProcessForAusAdPost);
                    break;
            }

        }


        private void StartProcessToPerformCarsScraperWithUrl(QueryInfo queryInfo)
        {
            IQueryProcessor processor = _unityContainer.Resolve<CarsProcessor>();
            processor.Start(queryInfo);
        }
        private void StartProcessToPerformHomeAndGardenScraperWithUrl(QueryInfo queryInfo)
        {
            IQueryProcessor processor = _unityContainer.Resolve<HomeAndGardenProcessor>();
            processor.Start(queryInfo);
        }
        private void StartProcessToPerformJobsScraperWithUrl(QueryInfo queryInfo)
        {
            IQueryProcessor processor = _unityContainer.Resolve<JobsProcessor>();
            processor.Start(queryInfo);
        }
        private void StartProcessToPerformRealEstateScraperWithUrl(QueryInfo queryInfo)
        {
            IQueryProcessor processor = _unityContainer.Resolve<RealEstateProcessor>();
            processor.Start(queryInfo);
        }
        private void StartProcessToPerformServiceForHireScraperWithUrl(QueryInfo queryInfo)
        {
            IQueryProcessor processor = _unityContainer.Resolve<ServiceForHireProcessor>();
            processor.Start(queryInfo);
        }
        private void StartProcessToPerformCommunityScraperWithUrl(QueryInfo queryInfo)
        {
            IQueryProcessor processor = _unityContainer.Resolve<CommunityProcessor>();
            processor.Start(queryInfo);
        }
        private void StartProcessToPerformPetsScraperWithUrl(QueryInfo queryInfo)
        {
            IQueryProcessor processor = _unityContainer.Resolve<PetsProcessor>();
            processor.Start(queryInfo);
        }
        private void StartProcessToPerformEletronicsAndComputerWithUrl(QueryInfo queryInfo)
        {
            IQueryProcessor processor = _unityContainer.Resolve<EletronicsAndComputerProcessor>();
            processor.Start(queryInfo);
        }
        private void StartProcessToPerformClothingAndJewelleryWithUrl(QueryInfo queryInfo)
        {
            IQueryProcessor processor = _unityContainer.Resolve<ClothingAndJewelleryProcessor>();
            processor.Start(queryInfo);
        }
        private void StartProcessToPerformSportsAndFitnessWithUrl(QueryInfo queryInfo)
        {
            IQueryProcessor processor = _unityContainer.Resolve<SportsAndFitnessProcessor>();
            processor.Start(queryInfo);
        }
        private void StartProcessToPerformResumesWithUrl(QueryInfo queryInfo)
        {
            IQueryProcessor processor = _unityContainer.Resolve<ResumesProcessor>();
            processor.Start(queryInfo);
        }
        private void StartProcessToPerformAntiquesWithUrl(QueryInfo queryInfo)
        {
            IQueryProcessor processor = _unityContainer.Resolve<AntiquesProcessor>();
            processor.Start(queryInfo);
        }
        private void StartProcessToPerformBooksMusicsAndGamesWithUrl(QueryInfo queryInfo)
        {
            IQueryProcessor processor = _unityContainer.Resolve<BooksMusicsAndGamesProcessor>();
            processor.Start(queryInfo);
        }
        private void StartProcessToPerformTickesWithUrl(QueryInfo queryInfo)
        {
            IQueryProcessor processor = _unityContainer.Resolve<TicketsProcessor>();
            processor.Start(queryInfo);
        }
        private void StartProcessToPerformBabyAndChildrenWithUrl(QueryInfo queryInfo)
        {
            IQueryProcessor processor = _unityContainer.Resolve<BabyAndChildrenProcessor>();
            processor.Start(queryInfo);
        }

        private void StartProcessToPerformBoatsAndJetSkisWithUrl(QueryInfo queryInfo)
        {
            IQueryProcessor processor = _unityContainer.Resolve<BoatsAndJetSkisProcessor>();
            processor.Start(queryInfo);
        }

        private void StartProcessForAusAdPost()
        {
            IQueryProcessor processor = _unityContainer.Resolve<BaseAusAdPostProcessor>();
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
