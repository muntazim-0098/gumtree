using GumtreeDominatorCore;
using GumtreeDominatorCore.Command;
using GumtreeDominatorCore.Utility;
using GumtreeUKCore.UKModel;
using System;
using System.Windows.Input;

namespace GumtreeUKCore.UKViewModel
{
    public class UKScraperViewModel : BindableBase
    {
        private UKScraperModel _UKScraperModel = new UKScraperModel();
        public ICommand AddQueryCommand { get; set; }
        public UKScraperViewModel()
        {
            AddQueryCommand = new BaseCommand<object>(sender => true, AddQuery);
          
        }

        private void AddQuery(object sender)
        {
            try
            {
               // var moduleSettingsUserControl = sender as ModuleSettingsUserControl<UKScraperViewModel, UKScraperModel>;

             //   moduleSettingsUserControl?.AddQuery(typeof(UKUsersQueries));
            }
            catch (Exception ex)
            {
                ex.DebugLog();
            }
        }

    }
}
