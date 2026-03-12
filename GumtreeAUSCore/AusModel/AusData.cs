using GumtreeDominatorCore.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeAUSCore.AusModel
{
    public class AusData : IData
    {
        public string Id { get; set; }
        public string Url { get; set; }
    }
}
