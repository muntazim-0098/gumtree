using GumtreeAUSCore.AusUtility;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Interfaces;
using GumtreeDominatorCore.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeAUSCore.AusFactories
{
    
    public class AusReportFactory : IReportFactory
    {
        public ObservableCollection<QueryInfo> GetSavedQuery(ActivityType subModuleName, string activitySettings)
        {
            return AusInitialize.GetModuleLibrary(subModuleName).AusUtilityFactory().AusReportFactory
                .GetSavedQuery(subModuleName, activitySettings);
        }

        public ObservableCollection<object> GetReportDetail(ReportModel reportModel,
            List<KeyValuePair<string, string>> queryDetails, CampaignDetails campaignDetails)
        {
            var activityType = (ActivityType)Enum.Parse(typeof(ActivityType), campaignDetails.SubModule);

            var baseFactory = AusInitialize.GetModuleLibrary(activityType);

            return baseFactory.AusUtilityFactory().AusReportFactory
                .GetCampaignsReport(reportModel, queryDetails, campaignDetails);
        }

        public void ExportReports(ActivityType activityType, string fileName, ReportType reportType)
        {
            var baseFactory = AusInitialize.GetModuleLibrary(activityType);

            baseFactory.AusUtilityFactory().AusReportFactory.ExportReports(reportType, fileName);
        }
    }
}
