using GumtreeAUSCore.AusModel;
using GumtreeDominatorCore;
using GumtreeDominatorCore.Interfaces;
using GumtreeDominatorCore.Utility;
using System;
using System.Net;

namespace GumtreeAUSCore.AusResponseHandler.CarsResponseHandler
{

    public class CarScraperResponseHandler : ResponseHandler
    {
        public CarScraperResponseHandler(IResponseParameter responeParameter) : base(responeParameter)
        {
            try
            {
                if (responeParameter?.Response == null)
                {
                    return;
                }
                if (!string.IsNullOrEmpty(responeParameter.Response))
                {
                    string pageSource = WebUtility.HtmlDecode(responeParameter.Response);
                    ////var jsondataResponse = Utilities.GetBetween(pageSource, "<script>(function() {window.APP_DATA =", ";})();</script><script>(function()");
                    ////if (jsondataResponse.Contains("\",\"no_adx_flag\":\"{\"policyViolated\":false,\"version\":1}"))
                    ////{
                    ////    var getvipdata = Utilities.GetBetween(jsondataResponse, "vip\":{\"item\":{\"id\":\"", "},\"thirdPartyAds\"");
                    ////    jsondataResponse = "{\"vip\":{\"item\":{\"id\":\"" + getvipdata + "}}";
                    ////}
                    //var jsondataResponse = Utilities.GetBetween(pageSource, "vip\":{\"item\":{\"id\":\"", "},\"thirdPartyAds\"");
                    //jsondataResponse = "{\"vip\":{\"item\":{\"id\":\"" + jsondataResponse + "}}";

                    //get json data
                    var jsondataResponse = Utilities.GetBetween(pageSource, "vip\":{\"item\":{\"id\":\"", "},\"thirdPartyAds\"");
                    jsondataResponse = "{\"vip\":{\"item\":{\"id\":\"" + jsondataResponse + "}}" + "jsondataendhere";
                    var descriptiondata = Utilities.GetBetween(jsondataResponse, "\"description\":\"", ",\"isDescriptionMasked\"").Replace("\"", "");
                    var vipdata = Utilities.GetBetween(jsondataResponse, "", "description");
                    var vipdata2 = Utilities.GetBetween(jsondataResponse, "isDescriptionMasked", "jsondataendhere");
                    jsondataResponse = vipdata + "description\":\"" + descriptiondata + "\"" + ",\"isDescriptionMasked" + vipdata2;
                    JsonHandler handler = new JsonHandler(jsondataResponse);
                    DataResult.Title = handler.GetElementValue("vip", "item", "title");
                    var description = handler.GetElementValue("vip", "item", "description").Replace("<br>","").Replace("<br/>", "").Replace("<br />","").Replace("\n","");
                    DataResult.Description = description.Replace("\r\n", "").Replace("\n", "").Replace("\r", "");

                    DataResult.AdId = handler.GetElementValue("vip", "item", "id");                   
                    DataResult.Price = handler.GetElementValue("vip", "item", "priceText");
                    if (string.IsNullOrEmpty(DataResult.Price))
                    {
                        DataResult.Price = handler.GetElementValue("vip", "item", "priceType");
                    }
                    DataResult.ImageUrl = handler.GetElementValue("vip", "item", "mainImageUrl");
                    var mainaddress = handler.GetElementValue("vip", "item", "mapAddress");
                    var addresses = mainaddress.Split(',');
                    if (addresses.Length == 1)
                    {
                        DataResult.City = addresses[0]?.Trim();
                    }
                    if (addresses.Length == 2)
                    {
                        DataResult.State = addresses[1]?.Trim();
                        DataResult.City = addresses[0]?.Trim();
                    }
                    if(addresses.Length==3)
                    {
                        DataResult.City = addresses[0].Trim()+addresses[1];
                        DataResult.State = addresses[2];
                    }

                    var mainAttributes = handler.GetJToken("vip", "item", "carAttributes");
                    foreach (var mainattribute in mainAttributes)
                    {
                        var data = handler.GetJTokenValue(mainattribute, "content");
                        var value = handler.GetJTokenValue(mainattribute, "name");

                        if (value.Equals("Date Listed"))
                        {
                            DataResult.Date_Listed = data;
                            continue;
                        }
                        if (value.Equals("Last Edited"))
                        {
                            DataResult.Last_Edited = data;
                            continue;
                        }
                        if (value.Equals("Registration Number"))
                        {
                            DataResult.Vehicle_RegistrationNumber = data;
                            continue;
                        }
                        if (value.Equals("Transmission"))
                        {
                            DataResult.Transmission = data;
                            continue;
                        }
                        if (value.Equals("Registration Expiry"))
                        {
                            DataResult.Registration_Expiry = data;
                            continue;
                        }
                        if (value.Equals("Air Conditioning"))
                        {
                            DataResult.Air_Conditioning = data;
                            continue;
                        }
                        if (value.Equals("Registered"))
                        {
                            DataResult.Vehicle_Registered = data;
                            continue;
                        }
                        if (value.Equals("Seller Type"))
                        {
                            DataResult.Seller_Type = data;
                            continue;
                        }
                        if (value.Equals("Drive Train"))
                        {
                            DataResult.Drive_Train = data;
                            continue;
                        }
                        if (value.Equals("Body Type"))
                        {
                            DataResult.VehicleBodyType = data;
                            continue;
                        }
                        if (value.Equals("Drive Train"))
                        {
                            DataResult.Drive_Train = data;
                            continue;
                        }
                        if (value.Equals("Make"))
                        {
                            DataResult.Make = data;
                            continue;
                        }
                        if (value.Equals("Kilometres")||value.Equals("KMs"))
                        {
                            DataResult.Kilometers = data;
                            continue;
                        }
                        if (value.Equals("Fuel Type"))
                        {
                            DataResult.Vehicle_FuelType = data;
                            continue;
                        }
                        if (value.Equals("Colour"))
                        {
                            DataResult.VehicleColour = data;
                            continue;
                        }
                        if (value.Equals("Variant"))
                        {
                            DataResult.Variant = data;
                            continue;
                        }
                        if (value.Equals("Year"))
                        {
                            DataResult.Year = data;
                            continue;
                        }
                        if (value.Equals("Model"))
                        {
                            DataResult.VehicleModel = data;
                            continue;
                        }
                        if (value.Equals("Stock Number"))
                        {
                            DataResult.Vehicle_StockNumber = data;
                            continue;
                        }
                        if (value.Equals("VIN"))
                        {
                            DataResult.VIN = data;
                            continue;
                        }
                        if (value.Equals("Truck Type"))
                        {
                            DataResult.Truck_Axle_Config = data;
                            continue;
                        }
                        if (value.Equals("Axle Config"))
                        {
                            //DataResult.Truck_Type = data;
                            continue;
                        }
                        if (value.Equals("Listing Type"))
                        {
                            DataResult.Listing_Type = data;
                            continue;
                        }
                        if (value.Equals("Warranty"))
                        {
                            DataResult.Vehicle_Warranty = data;
                            continue;
                        }
                        if (value.Equals("Displacement (cc)"))
                        {
                            DataResult.Displacement = data;
                            continue;
                        }
                        if (value.Equals("Bike Type"))
                        {
                            DataResult.Bike_Sub_Type = data;
                            continue;
                        }
                        if (value.Equals("Bike Sub-Type"))
                        {
                            DataResult.Bike_Sub_Type = data;
                            continue;
                        }
                        if (value.Equals("Seller Licence"))
                        {
                            DataResult.Seller_Licence = data;
                            continue;
                        }
                        if (value.Equals("Caravan Type"))
                        {
                            DataResult.Caravan_Type = data;
                            continue;
                        }
                        if (value.Equals("Seating Capacity (seats)"))
                        {
                            DataResult.Seating_Capacity = data;
                            continue;
                        }
                        if (value.Equals("Sleeping Capacity (people)"))
                        {
                            DataResult.Sleeping_capacity = data;
                            continue;
                        }
                        if (value.Equals("GVM (Gross Vehicle Mass)"))
                        {
                            DataResult.Gross_Vehicle_Mass = data;
                            continue;
                        }
                        if (value.Equals("Condition"))
                        {
                            DataResult.Condition = data;
                            continue;
                        }
                        if (value.Equals("COVID-19 Safety"))
                        {
                            DataResult.COVID_19_Safety = data;
                            continue;
                        }

                    }
                    //var metadata = handler.GetJToken("metadata", "analytics", "dataLayerData", "a", "attr");
                    //if (!string.IsNullOrEmpty(metadata.ToString()))
                    //{

                    //    DataResult.Vehicle_FuelType = handler.GetJTokenValue(metadata, "fueltype");
                    //    DataResult.Kilometers = handler.GetJTokenValue(metadata, "carmileageinkms");
                    //    DataResult.Vehicle_StockNumber = handler.GetJTokenValue(metadata, "stocknumber");
                    //    //DataResult.Vehicle_Registered = handler.GetJTokenValue(metadata, "registered");                        
                    //    DataResult.Make = handler.GetJTokenValue(metadata, "carmake");
                    //    //DataResult.Drive_Train = handler.GetJTokenValue(metadata, "drivetrain");
                    //    //DataResult.Transmission = handler.GetJTokenValue(metadata, "cartransmission");
                    //    DataResult.VehicleColour = handler.GetJTokenValue(metadata, "colour");
                    //    //DataResult.Air_Conditioning = handler.GetJTokenValue(metadata, "airconditioning");
                    //    //DataResult.Vehicle_Registered = handler.GetJTokenValue(metadata, "registrationexpiry_tdt");
                    //    DataResult.Variant = handler.GetJTokenValue(metadata, "variant");
                    //    DataResult.VehicleModel = handler.GetJTokenValue(metadata, "carmodel");
                    //    DataResult.VehicleBodyType = handler.GetJTokenValue(metadata, "carbodytype");
                    //    DataResult.VIN = handler.GetJTokenValue(metadata, "vin");
                    //    DataResult.Year = handler.GetJTokenValue(metadata, "caryear");
                    //}
                    
                   
                }
            }
            catch (Exception ex)
            {
                ex.DebugLog();
            }
        }

        public string ErrorMessage { get; set; }
        public AusScrapedData DataResult { get; set; } = new AusScrapedData();
    }
}
