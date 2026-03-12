using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeUKUI.Report
{
   public class AdPostDetailsReport
    {
        public int Id { get; set; }        

        public string Query { get; set; }
        public string QueryType { get; set; }
        public string QueryValue { get; set; }
        public string AccountName { get; set; }
        public string Keyword { get; set; }
        public string PostalCode { get; set; }
        public string AdTitle { get; set; }
        public string Description { get; set; }
        public string ImagePath { get; set; }
        public string Price { get; set; }
        public string PhoneNumber { get; set; }

        public string AdId { get; set; }
        public string PostedUrl { get; set; }
        public DateTime InteractionTime { get; set; }

    }
}
