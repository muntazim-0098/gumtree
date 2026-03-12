using GumtreeDominatorCore.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeAUSCore.AusModel
{
  
    public class SecondaryCategoryModel : BindableBase
    {
        private int _categoryid;

        public int Categoryid
        {
            get { return _categoryid; }
            set { SetProperty(ref _categoryid, value); }
        }

        private string _categoryName;

        public string CategoryName
        {
            get { return _categoryName; }
            set { SetProperty(ref _categoryName, value); }
        }

        private string _categoryCode;

        public string CategoryCode
        {
            get { return _categoryCode; }
            set { SetProperty(ref _categoryCode, value); }
        }

        private int _PrimaryCategoryId;

        public int PrimaryCategoryId
        {
            get { return _PrimaryCategoryId; }
            set { SetProperty(ref _PrimaryCategoryId, value); }
        }

    }
}
