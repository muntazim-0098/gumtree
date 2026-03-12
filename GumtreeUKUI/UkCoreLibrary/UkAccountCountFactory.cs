using GumtreeDominatorCore.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeUKUI.UkCoreLibrary
{
    public class UkAccountCountFactory : IAccountCountFactory
    {
        private static UkAccountCountFactory _instance;

        private UkAccountCountFactory()
        {
        }

        public static UkAccountCountFactory Instance
            => _instance ?? (_instance = new UkAccountCountFactory());
    }

}
