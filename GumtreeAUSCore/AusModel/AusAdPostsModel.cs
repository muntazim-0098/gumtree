using GumtreeDominatorCore.Models;
using GumtreeDominatorCore.Models.AusModel;
using GumtreeDominatorCore.Utility;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeAUSCore.AusModel
{
   
    public class AusAdPostsModel : ModuleSetting
    {
        public JobConfiguration SuperfastSpeed = new JobConfiguration
        {
            ActivitiesPerDay = new RangeUtilities(400, 600),
            ActivitiesPerHour = new RangeUtilities(40, 60),
            ActivitiesPerWeek = new RangeUtilities(2400, 3600),
            ActivitiesPerJob = new RangeUtilities(50, 75),
            DelayBetweenJobs = new RangeUtilities(65, 90),
            DelayBetweenActivity = new RangeUtilities(15, 30)
        };

        public JobConfiguration FastSpeed = new JobConfiguration
        {
            ActivitiesPerDay = new RangeUtilities(300, 500),
            ActivitiesPerHour = new RangeUtilities(35, 50),
            ActivitiesPerWeek = new RangeUtilities(2000, 3000),
            ActivitiesPerJob = new RangeUtilities(40, 60),
            DelayBetweenJobs = new RangeUtilities(70, 95),
            DelayBetweenActivity = new RangeUtilities(30, 60)
        };

        public JobConfiguration MediumSpeed = new JobConfiguration
        {
            ActivitiesPerDay = new RangeUtilities(200, 300),
            ActivitiesPerHour = new RangeUtilities(20, 30),
            ActivitiesPerWeek = new RangeUtilities(1200, 1800),
            ActivitiesPerJob = new RangeUtilities(25, 40),
            DelayBetweenJobs = new RangeUtilities(70, 100),
            DelayBetweenActivity = new RangeUtilities(60, 90)
        };

        public JobConfiguration SlowSpeed = new JobConfiguration
        {
            ActivitiesPerDay = new RangeUtilities(100, 150),
            ActivitiesPerHour = new RangeUtilities(15, 25),
            ActivitiesPerWeek = new RangeUtilities(800, 1200),
            ActivitiesPerJob = new RangeUtilities(10, 20),
            DelayBetweenJobs = new RangeUtilities(70, 120),
            DelayBetweenActivity = new RangeUtilities(90, 120)
        };

        public AusCreateAdPostInfo AusCreateAdPostInfo { get; set; } = new AusCreateAdPostInfo();

      

        private List<AusCreateAdPostInfo> _lstAusCreateAdPostInfo = new List<AusCreateAdPostInfo>();

        public List<AusCreateAdPostInfo> ListAdInfo
        {
            get { return _lstAusCreateAdPostInfo; }
            set { SetProperty(ref _lstAusCreateAdPostInfo, value); }
        }

        private ObservableCollection<AusCreateAdPostInfo> _obsAusCreateAdPostInfo = new ObservableCollection<AusCreateAdPostInfo>();

        public ObservableCollection<AusCreateAdPostInfo> ObsAusCreateAdPostInfo
        {
            get { return _obsAusCreateAdPostInfo; }
            set { SetProperty(ref _obsAusCreateAdPostInfo, value); }
        }

        private List<string> _lstImportAccount = new List<string>();

        public List<string> LstImportAccount
        {
            get { return _lstImportAccount; }
            set { SetProperty(ref _lstImportAccount, value); }
        }

    }
}
