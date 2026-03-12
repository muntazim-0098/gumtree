using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace GumtreeAUSCore.AusModel
{
    public class TreeCategory : INotifyPropertyChanged
    {
        public string Name { get; private set; }
        public List<TreeCategory> Children { get; private set; }
        public bool IsInitiallySelected { get; private set; }

        bool? _isChecked = false;
        TreeCategory _parent;
        public TreeCategory(string name)
        {
            Name = name;
            Children = new List<TreeCategory>();
        }
        public TreeCategory()
        {
            Children = new List<TreeCategory>();
        }

        public bool? IsChecked
        {
            get { return _isChecked; }
            set { SetIsChecked(value, true, true); }
        }

        void SetIsChecked(bool? value, bool updateChildren, bool updateParent)
        {
            if (value == _isChecked) return;

            _isChecked = value;

            if (updateChildren && _isChecked.HasValue) Children.ForEach(c => c.SetIsChecked(_isChecked, true, false));

            if (updateParent && _parent != null) _parent.VerifyCheckedState();

            NotifyPropertyChanged("IsChecked");
        }

        void VerifyCheckedState()
        {
            bool? state = null;

            for (int i = 0; i < Children.Count; ++i)
            {
                bool? current = Children[i].IsChecked;
                if (i == 0)
                {
                    state = current;
                }
                else if (state != current)
                {
                    state = null;
                    break;
                }
            }

            SetIsChecked(state, false, true);
        }

        public void Initialize()
        {
            foreach (TreeCategory child in Children)
            {
                child._parent = this;
                child.Initialize();
            }
        }

        void NotifyPropertyChanged(string info)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(info));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        #region LocationTreeView
        public static List<TreeCategory> SetLocationTree(string topLevel)
        {


            return null;
        }
        #endregion

        #region CategoryTreeView
        public static List<TreeCategory> SetCategoryTree(string topLevel)
        {


            return null;
        }
        #endregion

        public static List<string> GetTree()
        {
            List<string> selected = new List<string>();

            //select = recursive method to check each tree view item for selection (if required)

            return selected;

            //***********************************************************
            //From your window capture selected your treeview control like:   TreeViewModel root = (TreeViewModel)TreeViewControl.Items[0];
            //                                                                List<string> selected = new List<string>(TreeViewModel.GetTree());
            //***********************************************************
        }
    }
}
