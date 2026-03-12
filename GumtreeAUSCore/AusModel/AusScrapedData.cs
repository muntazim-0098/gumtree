using GumtreeDominatorCore.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeAUSCore.AusModel
{
   
    public class AusScrapedData : IData
    {
        public string Id { get; set; }
        public string Url { get; set; }
        public string Category { get; set; }
        public string Title { get; set; }
        public string State { get; set; }
        public string PhoneNumber { get; set; }
        public string AdId { get; set; }
        public string City { get; set; }       
        public string Price { get; set; }         
        public string Description { get; set; }       
        public long InteractionTime { get; set; }
        
        public string ImageUrl { get; set; }
        public string Date_Listed { get; set; }
        public string Last_Edited { get; set; }

        //common cars and vehicles properties
        public string Seller_Type { get; set; }
        public string VehicleModel { get; set; }
        public string VehicleBodyType { get; set; }
        public string Kilometers { get; set; }
        public string Drive_Train { get; set; }
        public string VehicleColour { get; set; }
        public string Vehicle_StockNumber { get; set; }
        public string Vehicle_RegistrationNumber { get; set; }
        public string Make { get; set; }
        public string Variant { get; set; }
        public string Year { get; set; }
        public string Transmission { get; set; }
        public string Vehicle_FuelType { get; set; }
        public string Air_Conditioning { get; set; }
        public string VIN { get; set; }
        public string Listing_Type { get; set; }
        public string Caravan_Type { get; set; }
        public string Seating_Capacity { get; set; }
        public string Sleeping_capacity { get; set; }
        public string Registration_Expiry { get; set; }
        public string Vehicle_Registered { get; set; }
        public string Vehicle_Warranty { get; set; }
        public string Condition { get; set; }
        public string Truck_Type { get; set; }
        public string Truck_Axle_Config { get; set; }
        public string Gross_Vehicle_Mass { get; set; }
        public string Bike_Type { get; set; }
        public string Bike_Sub_Type { get; set; }
        public string Displacement { get; set; }
        public string Seller_Licence { get; set; }

        //home and garden properties
        public string HomeandGarden_Brand { get; set; }
        public string HomeandGarden_Type { get; set; }
        public string Energy_Efficiency { get; set; }
        public string ABN { get; set; }
        public string Accreditation { get; set; }
        public string Services { get; set; }


        //comman properties for job category
        public string Salary_Type { get; set; }
        public string Job_Type { get; set; }
        public string Advertised_By { get; set; }
        public string Salary_Detail { get; set; }
       


        //comman properties for job category
        public string Business_Type { get; set; }
        public string For_Sale_By { get; set; }
        public string Availability { get; set; }
        public string Parking { get; set; }
        public string For_Rent_By { get; set; }
        public string Number_of_Bedrooms { get; set; }
        public string Number_of_Bathrooms { get; set; }
        public string Dwelling_Type { get; set; }
        public string Pet_Friendly { get; set; }
        public string Furnished { get; set; }
        public string Smoking { get; set; }
        public string Share_Basis { get; set; }
        public string Gender_Preference { get; set; }
        public string Size_in_squremeter { get; set; }

        //properties for service for hire
        public string Expertise { get; set; }

        //properties for community category
        public string Event_Dates { get; set; }


        //properties for pets category
        public string The_state_where_this_ad_will_be_found { get; set; }
        public string Breed { get; set; }
        public string Size { get; set; }
        public string Pets_Date_of_Birth { get; set; }
        public string Purebred { get; set; }
        public string Pet_Offered_By { get; set; }
        public string Microchip_no { get; set; }
        public string Pet_Age { get; set; }
        public string Rehome_From { get; set; }
        public string Breeder_Licence_no { get; set; }
        public string Exchange_Source_no { get; set; }

        //properties for eletronics and computer category
        public string Brand { get; set; }
        public string RAM_Computer_Memory { get; set; }
        public string Hard_Drive_Capacity { get; set; }
        public string Operating_System { get; set; }
        public string Storage_Capacity { get; set; }
        public string Lock_Status { get; set; }
        public string Color { get; set; }


        //properties for clothing and jewellery category
        public string Postage_Offered { get; set; }


        //properties for Tickets category
         public string Face_Value { get; set; }

        //properties for Baby and Children category
        public string Characters { get; set; }
        public string Age_Level { get; set; }


        //properties for Boats,jets and skis category
        public string Hull_Year { get; set; }
         public string Hull_Type { get; set; }
        public string Length { get; set; }
        public string Seats { get; set; }      

        public string COVID_19_Safety { get; set; }
        
    }
}
