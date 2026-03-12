using GumtreeAUSCore.AusModel;
using GumtreeDominatorCore;
using GumtreeDominatorCore.Interfaces;
using GumtreeDominatorCore.Utility;
using System;
using System.Net;

namespace GumtreeAUSCore.AusResponseHandler.PetsResponseHandler
{
   
    public class PetsScraperResponseHandler : ResponseHandler
    {
        public PetsScraperResponseHandler(IResponseParameter responeParameter) : base(responeParameter)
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
                        if (value.Equals("The state where this ad will be found"))
                        {
                            DataResult.The_state_where_this_ad_will_be_found = data;
                            continue;
                        }
                        if (value.Equals("Breed"))
                        {
                            DataResult.Breed = data;
                            continue;
                        }
                        if (value.Equals("Size"))
                        {
                            DataResult.Size = data;
                            continue;
                        }
                        if (value.Equals("Pet's Date of Birth")||value.Equals("Date of Birth"))
                        {
                            DataResult.Pets_Date_of_Birth = data;
                            continue;
                        }
                        if (value.Equals("Purebred"))
                        {
                            DataResult.Purebred = data;
                            continue;
                        }
                        if (value.Equals("Pet Offered By")||value.Equals("Offered By"))
                        {
                            DataResult.Pet_Offered_By = data;
                            continue;
                        }
                        if (value.Equals("Microchip no. (Req'd NSW, QLD, SA, ACT, VIC)"))
                        {
                            DataResult.Microchip_no = data;
                            continue;
                        }
                        if (value.Equals("Pet Age"))
                        {
                            DataResult.Pet_Age = data;
                            continue;
                        }
                        if (value.Equals("Rehome From"))
                        {
                            DataResult.Rehome_From = data;
                            continue;
                        }
                        if (value.Equals("Available"))
                        {
                            DataResult.Availability = data;
                            continue;
                        }
                        if (value.Equals("Breeder Licence no. (Req'd for ACT Breeders)"))
                        {
                            DataResult.Breeder_Licence_no = data;
                            continue;
                        }
                        if (value.Equals("Exchange Source no. (Req'd for VIC)"))
                        {
                            DataResult.Exchange_Source_no = data;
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
