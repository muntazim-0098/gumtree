using GumtreeAUSCore.AusModel;
using GumtreeAUSCore.AusViewModel.AdPost;
using GumtreeDominatorCore;
using GumtreeDominatorCore.Command;
using GumtreeDominatorCore.Diagnostics.Helpers;
using GumtreeDominatorCore.LogHelper;
using GumtreeDominatorCore.Models.AusModel;
using GumtreeDominatorCore.Utility;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace GumtreeAUSUI.CustomControl
{
    /// <summary>
    /// Interaction logic for AusAdPostQueryControl.xaml
    /// </summary>

    public partial class AusAdPostQueryControl : INotifyPropertyChanged
    {
        public static readonly DependencyProperty CurrentQueryProperty =
           DependencyProperty.Register("CurrentQuery", typeof(AusCreateAdPostInfo), typeof(AusAdPostQueryControl), new FrameworkPropertyMetadata(OnAvailableItemsChanged)
           {
               BindsTwoWayByDefault = true
           });

        // Using a DependencyProperty as the backing store for CurrentQuery.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty AusCreateAdPostInfoProperty =
            DependencyProperty.Register("AusCreateAdPostInfo", typeof(AusCreateAdPostInfo), typeof(AusAdPostQueryControl), new FrameworkPropertyMetadata(OnAvailableItemsChanged)
            {
                BindsTwoWayByDefault = true
            });


        // Using a DependencyProperty as the backing store for CommandParameter.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty CommandParameterProperty =
            DependencyProperty.Register("CommandParameter", typeof(object), typeof(AusAdPostQueryControl), new FrameworkPropertyMetadata(OnAvailableItemsChanged));


        // Using a DependencyProperty as the backing store for ListQueryInfo.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ListAdsInfoProperty =
            DependencyProperty.Register("ListAdInfo", typeof(ObservableCollection<AusCreateAdPostInfo>), typeof(AusAdPostQueryControl), new FrameworkPropertyMetadata(OnAvailableItemsChanged)
            {
                BindsTwoWayByDefault = true
            });

        // Using a DependencyProperty as the backing store for ListQueryInfo.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty TreeListInfoProperty =
            DependencyProperty.Register("lstCategory", typeof(ObservableCollection<TreeCategory>), typeof(AusAdPostQueryControl), new FrameworkPropertyMetadata(OnAvailableItemsChanged)
            {
                BindsTwoWayByDefault = true
            });
        private static readonly DependencyProperty AddAdCommandCommandProperty
            = DependencyProperty.Register("AddAusAdsCommand", typeof(ICommand), typeof(AusAdPostQueryControl));

        private static readonly DependencyProperty LoadAllCategoryCommandProperty
            = DependencyProperty.Register("LoadAllCategoryCommand", typeof(ICommand), typeof(AusAdPostQueryControl));

        private static readonly DependencyProperty importadCommandCommandProperty
          = DependencyProperty.Register("ImportAusadCommand", typeof(ICommand), typeof(AusAdPostQueryControl));

        // Using a DependencyProperty as the backing store for DeleteQueryCommand.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty DeleteAdCommandProperty =
            DependencyProperty.Register("DeleteAdCommand", typeof(ICommand), typeof(AusAdPostQueryControl));

        // Using a DependencyProperty as the backing store for DeleteMultipleAdCommand.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty DeleteMultipleAdCommandProperty =
            DependencyProperty.Register("DeleteMultipleAdCommand", typeof(ICommand), typeof(AusAdPostQueryControl));

        // Using a DependencyProperty as the backing store for IsExpanded.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty IsExpandedProperty =
            DependencyProperty.Register("IsExpanded", typeof(bool), typeof(AusAdPostQueryControl), new FrameworkPropertyMetadata(OnAvailableItemsChanged)
            {
                BindsTwoWayByDefault = true
            });

        public AusAdPostQueryControl()
        {
            InitializeComponent();
            MainGrid.DataContext = this;
            AusCreateAdPostInfo = new AusCreateAdPostInfo();
            ListAdInfo = new ObservableCollection<AusCreateAdPostInfo>();
            lstCategory = new ObservableCollection<TreeCategory>();            
            DeleteMultipleAdCommand = new BaseCommand<object>((sender) => true, DeleteMulipleExecute);
            
        }
        public AusCreateAdPostInfo AusCreateAdPostInfo
        {
            get => (AusCreateAdPostInfo)GetValue(AusCreateAdPostInfoProperty);
            set => SetValue(AusCreateAdPostInfoProperty, value);
        }
        public ObservableCollection<AusCreateAdPostInfo> ListAdInfo
        {
            get { return (ObservableCollection<AusCreateAdPostInfo>)GetValue(ListAdsInfoProperty); }
            set { SetValue(ListAdsInfoProperty, value); }
        }

        public ObservableCollection<TreeCategory> lstCategory
        {
            get { return (ObservableCollection<TreeCategory>)GetValue(TreeListInfoProperty); }
            set { SetValue(TreeListInfoProperty, value); }
        }
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        private void OnQuerySelect(object sender, RoutedEventArgs e)
        {

        }

        public ICommand AddAusAdsCommand
        {
            get { return (ICommand)GetValue(AddAdCommandCommandProperty); }
            set { SetValue(AddAdCommandCommandProperty, value); }
        }
        //LoadAllCategoryCommand
        public ICommand LoadAllCategoryCommand
        {
            get { return (ICommand)GetValue(LoadAllCategoryCommandProperty); }
            set { SetValue(LoadAllCategoryCommandProperty, value); }
        }

        public ICommand ImportAusadCommand
        {
            get { return (ICommand)GetValue(importadCommandCommandProperty); }
            set { SetValue(importadCommandCommandProperty, value); }
        }

        public ICommand DeleteAdCommand
        {
            get { return (ICommand)GetValue(DeleteAdCommandProperty); }
            set { SetValue(DeleteAdCommandProperty, value); }
        }

        public ICommand DeleteMultipleAdCommand
        {
            get { return (ICommand)GetValue(DeleteMultipleAdCommandProperty); }
            set { SetValue(DeleteMultipleAdCommandProperty, value); }
        }

        public bool IsExpanded
        {
            get { return (bool)GetValue(IsExpandedProperty); }
            set { SetValue(IsExpandedProperty, value); }
        }

        public object CommandParameter
        {
            get { return GetValue(CommandParameterProperty); }
            set { SetValue(CommandParameterProperty, value); }
        }

        private void SelectAll(bool isAllQuerySelected)
        {
            if (IsCheckFromList)
                return;
            ListAdInfo.ForEach(x =>
            {
                x.IsQuerySelected = isAllQuerySelected;
            });
        }

        public bool IsCheckFromList { get; set; }

        private bool _isAllQuerySelected;
        public bool IsAllQuerySelected
        {
            get
            {
                return _isAllQuerySelected;
            }
            set
            {
                if (_isAllQuerySelected == value)
                    return;
                _isAllQuerySelected = value;
                OnPropertyChanged(nameof(IsAllQuerySelected));
                SelectAll(_isAllQuerySelected);
                IsCheckFromList = false;
            }
        }



        public static void OnAvailableItemsChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            var newValue = e.NewValue;
        }

        private void ExportSelected(object sender, RoutedEventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "CSV file (.csv)|*.csv",
                    FileName = $"AdsVaues-{DateTime.Now.GetCurrentEpochTime()}"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    string filename = saveFileDialog.FileName;
                    using (var streamWriter = new StreamWriter(filename, true))
                    {

                        var selectedKeywords = ListAdInfo.Where(x => x.IsQuerySelected).ToList();


                        if (selectedKeywords.Count == 0)
                        {
                            Dialog.ShowDialog("Warning!", "Please select at least one keyword");
                            return;
                        }

                        foreach (var item in selectedKeywords)
                        {
                            streamWriter.WriteLine(
                                item.AccountName + "," +
                                item.AdTitle.AsCsvData() + "," +
                                item.Primarycategory + "," +
                                item.Secondarycategory + "," +
                                item.Description.AsCsvData() + "," +
                                item.ImagePath.AsCsvData() + "," +
                                item.Price.AsCsvData() + "," +
                                item.PhoneNumber + "," +
                                item.Location.AsCsvData() + "," +
                                item.Website
                                );
                        }

                        Dialog.ShowDialog("Export Keywords", $"Keywords successfully exported to [ {filename} ]");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.StackTrace);
            }
        }

        public List<string> AdCollection { get; set; } = new List<string>();
        private string ExcelFilepathUk = string.Empty;

        


        private void DeleteMulipleExecute(object obj)
        {
            try
            {
                if (IsAllQuerySelected)
                {
                    ListAdInfo.Clear();
                    IsAllQuerySelected = false;
                    return;
                }
                foreach (var queryInfo in ListAdInfo.ToList())
                {
                    if (queryInfo.IsQuerySelected)
                    {
                        ListAdInfo.Remove(queryInfo);

                    }
                }
            }
            catch (Exception ex)
            {
                ex.DebugLog();
            }
        }


        void GetQueryClickEventHandler()
        {
            var routedEventArgs = new RoutedEventArgs(GetQueryClickEvent);
            RaiseEvent(routedEventArgs);
        }

        /// <summary>
        /// Create a routed event which is registered to event manager with the characteristics 
        /// </summary>
        private static readonly RoutedEvent GetQueryClickEvent = EventManager.RegisterRoutedEvent("GetQueryClick",
            RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(AusAdPostQueryControl));
        public event PropertyChangedEventHandler PropertyChanged;
    }
}
