using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Models;
using GumtreeDominatorUIUtility.CustomControls;
using GumtreeDominatorUIUtility.ViewModel;
using GumtreeDominatorUIUtility.Views;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace GumtreeUKUI.TabManager
{
    /// <summary>
    /// Interaction logic for AccountTab.xaml
    /// </summary>
    public partial class AccountTab
    {
        public AccountTab(AccessorStrategies strategy)
        {
            Strategies = strategy;
            InitializeComponent();
            var items = new List<TabItemTemplates>
            {
                new TabItemTemplates
                {
                    Title = FindResource("LangKeyAccountsManager").ToString(),
                    Content = new Lazy<UserControl>(() =>
                        AccountManager.GetSingletonAccountManager("AccountManager", null, SocialNetworks.UK))
                },
                //new TabItemTemplates
                //{
                //    Title = "LangKeyAccountGrowth".FromResourceDictionary(),
                //    Content = new Lazy<UserControl>(() => ServiceLocator.Current.GetInstance<AccountGrowthControl>())
                //}
            };
            AccountTabs.ItemsSource = items;
        }

        public AccessorStrategies Strategies { get; }

        private void AccountManager_OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var textBlockDetails = (FrameworkElement)sender as TextBlock;
            if (textBlockDetails?.Text == FindResource("LangKeyAccountsManager").ToString() &&
                AccountManagerViewModel.GetSingletonAccountManagerViewModel().LastControlType != "AccountDetail")
                AccountManagerViewModel.GetSingletonAccountManagerViewModel().SelectedUserControl =
                    AccountCustomControl.GetAccountCustomControl(SocialNetworks.UK);
        }
    }
}
