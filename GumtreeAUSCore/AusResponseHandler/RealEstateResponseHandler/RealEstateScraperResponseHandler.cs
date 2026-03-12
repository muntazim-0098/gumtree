using GumtreeAUSCore.AusModel;
using GumtreeDominatorCore;
using GumtreeDominatorCore.Interfaces;
using GumtreeDominatorCore.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeAUSCore.AusResponseHandler.RealEstateResponseHandler
{

    public class RealEstateScraperResponseHandler : ResponseHandler
    {
        public RealEstateScraperResponseHandler(IResponseParameter responeParameter) : base(responeParameter)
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
                    //get json data
                    var jsondataResponse = Utilities.GetBetween(pageSource, "vip\":{\"item\":{\"id\":\"", "},\"thirdPartyAds\"");
                    jsondataResponse = "{\"vip\":{\"item\":{\"id\":\"" + jsondataResponse + "}}" + "jsondataendhere";
                    var descriptiondata = Utilities.GetBetween(jsondataResponse, "\"description\":\"", ",\"isDescriptionMasked\"").Replace("\"", "");
                    var vipdata = Utilities.GetBetween(jsondataResponse, "", "description");
                    var vipdata2 = Utilities.GetBetween(jsondataResponse, "isDescriptionMasked", "jsondataendhere");
                    jsondataResponse = vipdata + "description\":\"" + descriptiondata + "\"" + ",\"isDescriptionMasked" + vipdata2;

                    JsonHandler handler = new JsonHandler(jsondataResponse);
                    DataResult.Title = handler.GetElementValue("vip", "item", "title");
                    var description = handler.GetElementValue("vip", "item", "description").Replace("<br>", "").Replace("<br/>", "").Replace("<br />", "").Replace("\n", "");
                    DataResult.Description = description.Replace("\r\n", "").Replace("\n", "").Replace("\r", "");

                    DataResult.AdId = handler.GetElementValue("vip", "item", "id");
                    DataResult.Price = handler.GetElementValue("vip", "item", "priceText");
                    if(string.IsNullOrEmpty(DataResult.Price))
                    {
                        DataResult.Price = handler.GetElementValue("vip", "item", "priceType");
                    }
                    DataResult.ImageUrl = handler.GetElementValue("vip", "item", "mainImageUrl");
                    var mainaddress = handler.GetElementValue("vip", "item", "mapAddress");
                    var addresses = mainaddress.Split(',');
                    if (addresses.Length == 2)
                    {
                        DataResult.State = addresses[1]?.Trim();
                        DataResult.City = addresses[0]?.Trim();
                    }
                    if (addresses.Length == 1)
                    {                        
                        DataResult.City = addresses[0]?.Trim();
                    }
                    var mainAttributes = handler.GetJToken("vip", "item", "mainAttributes");
                    foreach (var mainattribute in mainAttributes)
                    {
                        var data = handler.GetJTokenValue(mainattribute, "name");
                        var value = handler.GetJTokenValue(mainattribute, "value");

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
                        if (value.Equals("Business Type"))
                        {
                            DataResult.Business_Type = data;
                            continue;
                        }
                        if (value.Equals("For Sale By"))
                        {
                            DataResult.For_Sale_By = data;
                            continue;
                        }
                        if (value.Equals("Available")||value.Equals("Availability"))
                        {
                            DataResult.Availability = data;
                            continue;
                        }
                        if (value.Equals("Parking"))
                        {
                            DataResult.Parking = data;
                            continue;
                        }
                        if (value.Equals("For Rent By"))
                        {
                            DataResult.For_Rent_By = data;
                            continue;
                        }
                        if (value.Equals("Number of Bedrooms")|| value.Equals("Bedrooms"))
                        {
                            DataResult.Number_of_Bedrooms = data;
                            continue;
                        }
                        if (value.Equals("Number of Bathrooms") || value.Equals("Bathrooms"))
                        {
                            DataResult.Number_of_Bathrooms = data;
                            continue;
                        }
                        if (value.Equals("Dwelling Type"))
                        {
                            DataResult.Dwelling_Type = data;
                            continue;
                        }
                        if (value.Equals("Pet Friendly"))
                        {
                            DataResult.Pet_Friendly = data;
                            continue;
                        }
                        if (value.Equals("Furnished"))
                        {
                            DataResult.Furnished = data;
                            continue;
                        }
                        if (value.Equals("Smoking"))
                        {
                            DataResult.Smoking = data;
                            continue;
                        }
                        if (value.Equals("Share Basis"))
                        {
                            DataResult.Share_Basis = data;
                            continue;
                        }
                        if (value.Equals("Gender Preference"))
                        {
                            DataResult.Gender_Preference = data;
                            continue;
                        }
                        if (value.Equals("Size (sqm)"))
                        {
                            DataResult.Size_in_squremeter = data;
                            continue;
                        }
                        

                    }
                    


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
