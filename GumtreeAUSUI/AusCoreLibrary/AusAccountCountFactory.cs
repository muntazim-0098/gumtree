using GumtreeDominatorCore.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeAUSUI.AusCoreLibrary
{
    
    public class AusAccountCountFactory : IAccountCountFactory
    {
        private static AusAccountCountFactory _instance;

        private AusAccountCountFactory()
        {
        }

        public static AusAccountCountFactory Instance
            => _instance ?? (_instance = new AusAccountCountFactory());
    }
}
