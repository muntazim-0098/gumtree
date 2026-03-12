using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeUKCore.UKModel
{
    public interface IUKScraperModel
    {

    }

    class UKScraperModel :  IUKScraperModel
    {
        public List<string> ListQueryType { get; set; } = new List<string>();


    }
}
