using GumtreeDominatorCore.Models;
using GumtreeUKUI.UkViews.AddPost;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace GumtreeUKUI.TabManager
{
    /// <summary>
    /// Interaction logic for AdPostTab.xaml
    /// </summary>
   
    public partial class AdPostTab
    {
        public AdPostTab()
        {
            InitializeComponent();
            var tabItems = new List<TabItemTemplates>
            {
                new TabItemTemplates
                {
                    Title = FindResource("LangKeyAdPosts").ToString(),
                    Content = new Lazy<UserControl>(AdPosts.GetSingeltonObjectAdPostsConfig)
                }

            };

            PostScraperTabs.ItemsSource = tabItems;
        }

        private static AdPostTab CurrentScraperTab { get; set; }

        /// <summary>
        ///     GetSingeltonObjectInstaLikerInstaCommenterTab is used to get the object of the current user control,
        ///     if object is already created then its won't create a new object, simply it returns already created object,
        ///     otherwise create a new object and then its return.
        /// </summary>
        /// <returns>Current UI class object</returns>
        public static AdPostTab GetSingeltonObjectAdPostTab()
        {
            return CurrentScraperTab ?? (CurrentScraperTab = new AdPostTab());
        }

        public void SetIndex(int index)
        {
            PostScraperTabs.SelectedIndex = index;
        }
    }
}
