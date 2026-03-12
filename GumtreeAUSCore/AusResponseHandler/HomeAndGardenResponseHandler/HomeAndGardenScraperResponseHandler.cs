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

namespace GumtreeAUSCore.AusResponseHandler.HomeAndGardenResponseHandler
{
    
    public class HomeAndGardenScraperResponseHandler : ResponseHandler
    {
        public HomeAndGardenScraperResponseHandler(IResponseParameter responeParameter) : base(responeParameter)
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
                    if (string.IsNullOrEmpty(DataResult.Price))
                    {
                        DataResult.Price = handler.GetElementValue("vip", "item", "priceType");
                    }
                    DataResult.Services = handler.GetElementValue("vip", "item", "areasOfExpertise").Replace("[", "").Replace("]", "").Replace("\"", "").Replace("\r\n", "").Trim();
                    DataResult.ImageUrl = handler.GetElementValue("vip", "item", "mainImageUrl");
                    var mainaddress = handler.GetElementValue("vip", "item", "mapAddress");                    
                    var addresses = mainaddress.Split(',');
                    if (addresses.Length == 2||addresses.Length==3)
                    {
                        DataResult.State = addresses[1]?.Trim();
                        DataResult.City = addresses[0]?.Trim();
                    }
                    if(addresses.Length==1)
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
                        if (value.Equals("Condition"))
                        {
                            DataResult.Condition = data;
                            continue;
                        }
                        if (value.Equals("Brand"))
                        {
                            DataResult.HomeandGarden_Brand = data;
                            continue;
                        }
                        if (value.Equals("Type"))
                        {
                            DataResult.HomeandGarden_Type = data;
                            continue;
                        }
                        if (value.Equals("Energy Efficiency"))
                        {
                            DataResult.Energy_Efficiency = data;
                            continue;
                        }
                        if (value.Equals("ABN"))
                        {
                            DataResult.ABN = data;
                            continue;
                        }
                        if (value.Equals("Accreditation"))
                        {
                            DataResult.Accreditation = data;
                            continue;
                        }
                        if (value.Equals("services"))
                        {
                            DataResult.Services = data;
                            continue;
                        }
                        if (value.Equals("COVID-19 Safety"))
                        {
                            DataResult.COVID_19_Safety = data;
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
