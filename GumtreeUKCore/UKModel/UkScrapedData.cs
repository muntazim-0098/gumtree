using GumtreeDominatorCore.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeUKCore.UKModel
{
    public class UkScrapedData : IData
    {
        public string Id { get; set; }
        public string Url { get; set; }
        public string Category { get; set; }
        public string Title { get; set; }
        public string State { get; set; }
        public string PhoneNumber { get; set; }

        public string Location_PostCode { get; set; }

        public string City { get; set; }
        public string City1 { get; set; }
        public string City2 { get; set; }
        public string Price { get; set; }
        public string Website { get; set; }

        public string Posted { get; set; }

        public string MotorFuelType { get; set; }

        public string MotorManufactureYear { get; set; }
        public string MotorModel { get; set; }

        public string MotorBodyType { get; set; }
        public string MotorColor { get; set; }
        public string MotorMileage { get; set; }

        public string MotorTransmission { get; set; }
        public string MotorMake { get; set; }

        public string MotorEngineSize { get; set; }
        public string PropertyType { get; set; }
        public string RentalAmount { get; set; }
        public string DateAvailable { get; set; }
        public string NumberOfBeds { get; set; }
        public string RoomType { get; set; }
        public string Available_to_Couples { get; set; }
        public string PriceFrequency { get; set; }
        public string SellerType { get; set; }
        public string SellerName { get; set; }

        public string ReadyForReHome { get; set; }
        public string DateOfBirth { get; set; }

        public string Description { get; set; }
        public string OptainedDate { get; set; }
        public long InteractionTime { get; set; }
        public string PCID { get; set; }
        public string ImageUrl { get; set; }


        public string Job_Language { get; set; }
        public string Job_Level { get; set; }
        public string JOb_Hours { get; set; }
        public string Salary { get; set; }
        public string Recruiter { get; set; }
        public string Closes { get; set; }
        public string Contract_type { get; set; }
        public string Recruiter_type { get; set; }

        public string Pets_age { get; set; }
        public string Ready_to_leave { get; set; }


    }
}
