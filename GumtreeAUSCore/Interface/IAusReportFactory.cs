using GumtreeAUSCore.AusLibrary.DAL;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeAUSCore.Interface
{
   
    public interface IAusReportFactory
    {
        string Header { get; set; }
        ObservableCollection<QueryInfo> GetSavedQuery(ActivityType subModuleName, string activitySettings);

        ObservableCollection<object> GetCampaignsReport(ReportModel reportModel,
            List<KeyValuePair<string, string>> queryDetails, CampaignDetails campaignDetails);

        void ExportReports(ReportType dataSelectionType, string fileName);

        //void ExportReports(ActivityType subModule, string fileName, ReportType reportType);
        IList GetAccountReport(IDbAccountService dataBase);
    }
}
