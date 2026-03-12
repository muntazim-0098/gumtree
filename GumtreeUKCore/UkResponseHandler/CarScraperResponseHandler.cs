using GumtreeDominatorCore;
using GumtreeDominatorCore.Interfaces;
using GumtreeDominatorCore.Utility;
using GumtreeUKCore.UKModel;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace GumtreeUKCore.UkResponseHandler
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
                    var jsonresponsepcid =WebUtility.UrlDecode( Utilities.GetBetween(pageSource, "window.clientData = \"", "\";</script>").Trim());
                    if (!string.IsNullOrEmpty(jsonresponsepcid)&& jsonresponsepcid.IsValidJson())
                    {
                        JsonHandler handler = new JsonHandler(jsonresponsepcid);

                        //ad details
                        DataResult.Title = handler.GetElementValue("adDetails", "title")?.ToString();
                        var addresss = handler.GetElementValue("adDetails", "address")?.ToString();
                        var add = addresss.Split(',');
                        if (add.Length == 2)
                        {
                            DataResult.State = add[1]?.Trim();
                            DataResult.City = add[0]?.Trim();
                        }
                        try
                        {
                            DataResult.SellerType = handler.GetElementValue("adDetails", "attributes", "commonAttributes", 0, "value")?.ToString();
                            DataResult.Posted = handler.GetElementValue("adDetails", "attributes", "commonAttributes", 1, "value")?.ToString();
                        }
                        catch (Exception)
                        {
                        }

                        DataResult.Description = handler.GetElementValue("adDetails", "description", 0)?.ToString().AsCsvData(); 
                        if (string.IsNullOrEmpty(DataResult.Description) || DataResult.Description.Equals("\"\""))
                            DataResult.Description = handler.GetElementValue("adDetails", "description", 1)?.ToString().AsCsvData(); 
                        DataResult.Price = handler.GetElementValue("adDetails", "price")?.ToString();
                        //vehicle specificaition here
                        DataResult.MotorManufactureYear = handler.GetElementValue("displayAds", "config", "targeting", "g_cy")?.ToString();
                        DataResult.MotorBodyType = handler.GetElementValue("displayAds", "config", "targeting", "vehicle_body_type")?.ToString();
                        DataResult.MotorMileage = handler.GetElementValue("displayAds", "config", "targeting", "vehicle_mileage")?.ToString() + "miles";
                        DataResult.MotorTransmission = handler.GetElementValue("displayAds", "config", "targeting", "vehicle_transmission")?.ToString();
                        DataResult.MotorEngineSize = handler.GetElementValue("displayAds", "config", "targeting", "vehicle_engine_size")?.ToString() + "cc";
                        DataResult.MotorFuelType = handler.GetElementValue("displayAds", "config", "targeting", "vehicle_fuel_type")?.ToString();
                        DataResult.MotorColor = handler.GetElementValue("displayAds", "config", "targeting", "vehicle_colour")?.ToString();
                        DataResult.SellerType = handler.GetElementValue("displayAds", "config", "targeting", "seller_type")?.ToString();
                        DataResult.PCID = handler.GetElementValue("adDetails", "postcode");
                        if (string.IsNullOrEmpty(DataResult.PCID))
                            DataResult.PCID = Utilities.GetBetween(pageSource, "pcid\":\"", "\"}");
                        DataResult.ImageUrl = handler.GetElementValue("images", 0)?.ToString();
                        DataResult.SellerName = handler.GetElementValue("sellerContactDetails", "contactName")?.ToString();
                        DataResult.Location_PostCode= handler.GetElementValue("baseConfig", "location")?.ToString();
                    }
                    else
                    {

                        DataResult.Title = HtmlParseUtility.GetInnerHtmlFromTagName(pageSource, "h1", "id", "ad-title");
                        if (string.IsNullOrEmpty(DataResult.Title))
                            DataResult.Title = HtmlParseUtility.GetInnerHtmlFromTagName(pageSource, "h1", "class", "css-1uk1gs8 e1pt9h6u3");
                        if (string.IsNullOrEmpty(DataResult.Title))
                            DataResult.Title = HtmlParseUtility.GetInnerHtmlFromTagName(pageSource, "h1", "data-q", "vip-title");
                        DataResult.SellerName = HtmlParseUtility.GetStringInnerHtmlFromClassName(pageSource, " truncate-line space-mbn");
                        if (string.IsNullOrEmpty(DataResult.SellerName))
                            DataResult.SellerName = HtmlParseUtility.GetInnerHtmlFromTagName(pageSource, "h2", "class", "truncate-line seller-rating-block-name");
                        DataResult.Location_PostCode = Utilities.GetBetween(pageSource, "header-search-location-type-ahead\" value=\"", "\">");
                        if (string.IsNullOrEmpty(DataResult.Location_PostCode))
                            DataResult.Location_PostCode = Utilities.GetBetween(pageSource, "data-testid=\"input-header-search-location\" value=\"", "\">");

                        if (string.IsNullOrEmpty(DataResult.Location_PostCode))
                        {
                            var mainpageurl = Utilities.GetBetween(pageSource, "class=\"txt-emphasis\" href=\"", "\" data-history-back");
                            if (mainpageurl.Contains("/") && mainpageurl.Contains("="))
                            {
                                DataResult.Location_PostCode = Regex.Split(mainpageurl, "=").Last();
                            }
                            else
                            {
                                DataResult.Location_PostCode = Regex.Split(mainpageurl, "/").Last();
                            }
                        }
                        if (string.IsNullOrEmpty(DataResult.Location_PostCode))
                            DataResult.Location_PostCode = Utilities.GetBetween(pageSource, "name=\"search_location\" value=\"", "\">");
                        var address = HtmlParseUtility.GetInnerHtmlFromTagName(pageSource, "span", "itemprop", "address");
                        if (string.IsNullOrEmpty(address))
                            address = HtmlParseUtility.GetInnerHtmlFromTagName(pageSource, "h4", "data-q", "ad-location");
                        var addresses = address.Split(',');
                        if (addresses.Length == 2)
                        {
                            DataResult.State = addresses[1]?.Trim();
                            DataResult.City = addresses[0]?.Trim();
                        }
                        var rawAttributes = HtmlParseUtility.GetListInnerHtmlFromTagName(pageSource, "dl", "class", "attributes-group attributes-entry");
                        if (rawAttributes.Count <= 0)
                            rawAttributes = HtmlParseUtility.GetListInnerHtmlFromTagName(pageSource, "dl", "data-q", "attribute-row");
                        if (rawAttributes.Count == 0 && pageSource.Contains("dl-attribute-list attribute-list"))
                            rawAttributes = HtmlParseUtility.GetListInnerHtmlFromTagName(pageSource, "div", "class", "grid-col-12 grid-col-l-6 ");

                        foreach (var attribute in rawAttributes)
                        {
                            var type = HtmlParseUtility.GetInnerHtmlFromTagName(attribute, "dt", "class", "attributes-group-label");
                            if (string.IsNullOrEmpty(type))
                                type = HtmlParseUtility.GetInnerHtmlFromTagName(attribute, "dt", "data-q", "car-header-attribute");

                            var value = HtmlParseUtility.GetInnerHtmlFromTagName(attribute, "dd", "class", "attributes-group-value");
                            if (string.IsNullOrEmpty(value))
                                value = HtmlParseUtility.GetInnerHtmlFromTagName(attribute, "dd", "data-testid", "attribute-value");
                            if (type.ToLower().Equals("seller type"))
                            {
                                DataResult.SellerType = value;
                            }
                            if (type.Equals("Posted"))
                            {
                                DataResult.Posted = value;
                            }
                        }

                        var specifications = HtmlParseUtility.GetListInnerHtmlFromTagName(pageSource, "tr", "class", "attributes-group-row");
                        if (specifications.Count <= 0)
                        {
                            specifications = HtmlParseUtility.GetListInnerHtmlFromTagName(pageSource, "li", "class", "css-8dqqi0 e14ksbtl5");
                        }
                        foreach (var spec in specifications)
                        {
                            var type = HtmlParseUtility.GetInnerTextFromTagName(spec, "th", "class", "attributes-group-label")?.Trim();
                            if (string.IsNullOrEmpty(type))
                                type = HtmlParseUtility.GetInnerTextFromTagName(spec, "div", "data-q", "css-1uei4cg e14ksbtl4")?.Trim();

                            var value = HtmlParseUtility.GetInnerTextFromTagName(spec, "td", "class", "attributes-group-value")?.Trim().Replace("\n", " ");
                            if (string.IsNullOrEmpty(value))
                                value = HtmlParseUtility.GetInnerTextFromTagName(spec, "div", "class", "css-1361o8e e14ksbtl3")?.Trim().Replace("\n", " ");
                            if (type.Equals("Year"))
                            {
                                DataResult.MotorManufactureYear = value;
                            }
                            if (type.ToLower().Equals("body type"))
                            {
                                DataResult.MotorBodyType = value;
                            }
                            if (type.Equals("Mileage"))
                            {
                                DataResult.MotorMileage = value;
                            }
                            if (type.Equals("Transmission"))
                            {
                                DataResult.MotorTransmission = value;

                            }
                            if (type.ToLower().Equals("engine size"))
                            {
                                DataResult.MotorEngineSize = value;
                            }
                            if (type.ToLower().Equals("fuel type"))
                            {
                                DataResult.MotorFuelType = value;
                            }
                            if (type.Equals("Colour"))
                            {
                                DataResult.MotorColor = value;
                            }
                            if (type.ToLower().Equals("seller type"))
                            {
                                DataResult.SellerType = value;
                            }

                        }

                        DataResult.Description = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "p", "class", "ad-description")?.Trim();
                        if (string.IsNullOrEmpty(DataResult.Description))
                            DataResult.Description = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "p", "itemprop", "description").AsCsvData();

                        DataResult.Price = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "strong", "class", "ad-price txt-xlarge txt-emphasis inline-block")?.Trim();
                        if (string.IsNullOrEmpty(DataResult.Price))
                            DataResult.Price = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "h3", "data-q", "ad-price")?.Trim();
                        try
                        {
                            DataResult.ImageUrl = HtmlParseUtility.GetAttributeValueFromTagName(pageSource, "meta", "property", "og:image", "content")?.ToString();
                        }
                        catch (Exception)
                        {
                        }
                        var pcid = HtmlParseUtility.GetInnerHtmlFromTagName(pageSource, "a", "class", "truncate-line")?.Trim();
                        if (!string.IsNullOrEmpty(pcid))
                        {
                            DataResult.PCID = Regex.Replace(pcid, @"[^\d]", "");
                        }
                        if (string.IsNullOrEmpty(DataResult.PCID))
                            DataResult.PCID = Utilities.GetBetween(pageSource, "pcid\":\"", "\"},");
                    }
                    

                    DataResult.PhoneNumber = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "strong", "class", "txt-large txt-emphasis form-row-label")?.Trim();
                    if (string.IsNullOrEmpty(DataResult.PhoneNumber))
                        DataResult.PhoneNumber = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "span", "class", "txt-large txt-emphasis form-row-label")?.Trim();
                    if (string.IsNullOrEmpty(DataResult.PhoneNumber))
                        DataResult.PhoneNumber = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "h2", "class", "seller-phone-number-title")?.Trim();

                    

                }
                if(DataResult != null && ErrorMessage == null)
                {
                    Success = true;
                }
            }
            catch (Exception ex)
            {
                ex.DebugLog();
            }
        }

        public string ErrorMessage { get; set; }
        public UkScrapedData DataResult { get; set; } = new UkScrapedData();
    }
}
