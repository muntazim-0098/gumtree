using GumtreeDominatorCore;
using GumtreeDominatorCore.Command;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Enums.UkQuery;
using GumtreeDominatorCore.Models;
using GumtreeDominatorCore.Utility;
using GumtreeDominatorUIUtility.CustomControls;
using GumtreeUKCore.UKModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace GumtreeUKCore.UKViewModel.Scraper
{   
    public class PropertyScraperViewModel : BindableBase
    {
        private DataScraperModel _dataScraperModel = new DataScraperModel();

        public PropertyScraperViewModel()
        {
            DataScraperModel.ListQueryType.Clear();
            if (DataScraperModel.ListQueryType.Count == 0)
            {
                DataScraperModel.ListQueryType.Add(Application.Current
                    .FindResource(UkQuery.SearchByUrl.GetDescriptionAttr())?.ToString());
                DataScraperModel.ListQueryType.Add(Application.Current
                    .FindResource(UkQuery.PropertyForSale.GetDescriptionAttr())?.ToString());
                DataScraperModel.ListQueryType.Add(Application.Current
                    .FindResource(UkQuery.PropertyToRent.GetDescriptionAttr())?.ToString());
               
            }
            //Enum.GetValues(typeof(UkQuery)).Cast<UkQuery>().ForEach(query =>
            //{
            //    DataScraperModel.ListQueryType.Add(Application.Current.FindResource(query.GetDescriptionAttr())
            //        ?.ToString());
            //});

            DataScraperModel.JobConfiguration = new JobConfiguration
            {
                ActivitiesPerJobDisplayName =
                    Application.Current.FindResource("LangKeyNumberOfDataScrapPerJob")?.ToString(),
                ActivitiesPerHourDisplayName =
                    Application.Current.FindResource("LangKeyNumberOfDataScrapPerHour")?.ToString(),
                ActivitiesPerDayDisplayName =
                    Application.Current.FindResource("LangKeyNumberOfDataScrapPerDay")?.ToString(),
                ActivitiesPerWeekDisplayName =
                    Application.Current.FindResource("LangKeyNumberOfUserScrapPerWeek")?.ToString(),
                IncreaseActivityDisplayName = Application.Current.FindResource("LangKeyMaxScrapingPerDay")?.ToString(),
                RunningTime = RunningTimes.DayWiseRunningTimes,
                Speeds = Enum.GetNames(typeof(ActivitySpeed)).ToList()
            };

            AddQueryCommand = new BaseCommand<object>(sender => true, AddQuery);
            CustomFilterCommand = new BaseCommand<object>(sender => true, CustomFilter);
            DeleteQueryCommand = new BaseCommand<object>(sender => true, DeleteQuery);
            DeleteMulipleCommand = new BaseCommand<object>(sender => true, DeleteMuliple);
        }

        public DataScraperModel DataScraperModel
        {
            get => _dataScraperModel;
            set
            {
                if ((_dataScraperModel == null) & (_dataScraperModel == value))
                    return;
                SetProperty(ref _dataScraperModel, value);
            }
        }

        public DataScraperModel Model => DataScraperModel;


        #region Commands

        public ICommand AddQueryCommand { get; set; }
        public ICommand CustomFilterCommand { get; set; }
        public ICommand DeleteQueryCommand { get; set; }
        public ICommand AddMessagesCommand { get; set; }
        public ICommand DeleteMulipleCommand { get; set; }

        #endregion

        #region Methods

        private void CustomFilter(object sender)
        {
            try
            {
                var moduleSettingsUserControl =
                    sender as ModuleSettingsUserControl<PropertyScraperViewModel, DataScraperModel>;
                if (moduleSettingsUserControl == null)
                    throw new ArgumentNullException(nameof(moduleSettingsUserControl));
                moduleSettingsUserControl.CustomFilter();
            }
            catch (Exception ex)
            {
                ex.DebugLog();
            }
        }


        private static void AddQuery(object sender)
        {
            try
            {
                var moduleSettingsUserControl =
                    sender as ModuleSettingsUserControl<PropertyScraperViewModel, DataScraperModel>;
                moduleSettingsUserControl?.AddQuery(typeof(UkQuery));
            }
            catch (Exception ex)
            {
                ex.DebugLog();
            }
        }

        private void DeleteQuery(object sender)
        {
            try
            {
                var currentQuery = sender as QueryInfo;

                if (Model.SavedQueries.Any(x => currentQuery != null && x.Id == currentQuery.Id))
                    Model.SavedQueries.Remove(currentQuery);
            }
            catch (Exception ex)
            {
                ex.DebugLog();
            }
        }

        private void DeleteMuliple(object sender)
        {
            var selectedQuery = Model.SavedQueries.Where(x => x.IsQuerySelected).ToList();
            try
            {
                foreach (var currentQuery in selectedQuery)
                    try
                    {
                        if (Model.SavedQueries.Any(x => currentQuery != null && x.Id == currentQuery.Id))
                            Model.SavedQueries.Remove(currentQuery);
                    }
                    catch (Exception ex)
                    {
                        ex.DebugLog();
                    }
            }
            catch (Exception ex)
            {
                ex.DebugLog();
            }
        }

        #endregion
    }
}
