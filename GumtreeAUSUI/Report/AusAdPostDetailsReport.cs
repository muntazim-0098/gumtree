using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeAUSUI.Report
{    
    public class AusAdPostDetailsReport
    {
        public int Id { get; set; }

        public string Query { get; set; }
        public string QueryType { get; set; }
        public string QueryValue { get; set; }
        public string AccountName { get; set; }
        public string Main_category { get; set; }
        public string Sub_category { get; set; }
        public string tertiarycategory { get; set; }
        public string AdTitle { get; set; }
        public string Description { get; set; }
        public string ImagePath { get; set; }
        public string Price { get; set; }
        public string PhoneNumber { get; set; }
        public string Location { get; set; }
        public string Website { get; set; }

        public string AdId { get; set; }
        public string PostedUrl { get; set; }
        public DateTime InteractionTime { get; set; }

    }
}
