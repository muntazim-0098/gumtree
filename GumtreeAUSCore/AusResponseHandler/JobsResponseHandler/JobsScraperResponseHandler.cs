using GumtreeAUSCore.AusModel;
using GumtreeDominatorCore;
using GumtreeDominatorCore.Interfaces;
using GumtreeDominatorCore.Utility;
using System;
using System.Net;
using System.Text.RegularExpressions;

namespace GumtreeAUSCore.AusResponseHandler.JobsResponseHandler
{
    
     public class JobsScraperResponseHandler : ResponseHandler
    {
        public JobsScraperResponseHandler(IResponseParameter responeParameter) : base(responeParameter)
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
                    var descriptiondata = Utilities.GetBetween(jsondataResponse, "\"description\":\"", ",\"isDescriptionMasked\"").Replace("\"", "").Replace("\\","");
                    var vipdata = Utilities.GetBetween(jsondataResponse, "", "description");
                    var vipdata2 = Utilities.GetBetween(jsondataResponse, "isDescriptionMasked", "jsondataendhere");
                    jsondataResponse = vipdata + "description\":\"" + descriptiondata + "\"" + ",\"isDescriptionMasked" + vipdata2;
                    
                    JsonHandler handler = new JsonHandler(jsondataResponse);
                    DataResult.Title = handler.GetElementValue("vip", "item", "title");
                    DataResult.Description = handler.GetElementValue("vip", "item", "description");
                    DataResult.Description = DataResult.Description.Replace("\r\n", "").Replace("\n", "").Replace("\r", "").Replace("u003c", "<").Trim();
                    if(!string.IsNullOrEmpty(DataResult.Description))
                    {
                        DataResult.Description = Regex.Replace(DataResult.Description, "<.*?>", string.Empty);
                    }
                                  

                    DataResult.AdId = handler.GetElementValue("vip", "item", "id");                   
                    var mainaddress = handler.GetElementValue("vip", "proseller", "locationAddress");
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
                        if (value.Equals("Salary Type"))
                        {
                            DataResult.Salary_Type = data;
                            continue;
                        }
                        if (value.Equals("Job Type"))
                        {
                            DataResult.Job_Type = data;
                            continue;
                        }
                        if (value.Equals("Salary Detail"))
                        {
                            DataResult.Salary_Detail = data;
                            continue;
                        }
                        if (value.Equals("Advertised By"))
                        {
                            DataResult.Advertised_By = data;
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
