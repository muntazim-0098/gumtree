using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeUKUI.Report
{    
    public class JobsScraperDetails
    {
        public int Id { get; set; }

        public string AccountName { get; set; }

        public string Query { get; set; }

        public string QueryType { get; set; }
        public string QueryValue { get; set; }
        public string Url { get; set; }
        public string Category { get; set; }
        public string Title { get; set; }
        public string State { get; set; }
        public string PhoneNumber { get; set; }       
        public string Price { get; set; }
        public string Website { get; set; }
        public string Posted { get; set; }
        public string City { get; set; }
        public string Job_Language { get; set; }
        public string Job_Level { get; set; }
        public string JOb_Hours { get; set; }
        public string Salary { get; set; }
        public string Recruiter { get; set; }
        public string Closes { get; set; }
        public string Contracttype { get; set; }
        public string Recruiter_type { get; set; }     

        public string Description { get; set; }
       
        public DateTime InteractionTime { get; set; }
        public string SellerName { get; set; }
        public string postcode { get; set; }

    }
}
