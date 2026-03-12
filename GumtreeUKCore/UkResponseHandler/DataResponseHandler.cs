using GumtreeDominatorCore;
using GumtreeDominatorCore.Interfaces;
using GumtreeDominatorCore.Utility;
using GumtreeUKCore.UKModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeUKCore.UkResponseHandler
{

    public class DataResponseHandler : ResponseHandler
    {
        public DataResponseHandler(IResponseParameter responeParameter) : base(responeParameter)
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
                    DataResult.Title = HtmlParseUtility.GetInnerHtmlFromTagName(pageSource, "h1", "id", "ad-title");
                    DataResult.SellerName = HtmlParseUtility.GetStringInnerHtmlFromClassName(pageSource, " truncate-line space-mbn");
                    if (string.IsNullOrEmpty(DataResult.Title))
                        DataResult.Title = HtmlParseUtility.GetInnerHtmlFromTagName(pageSource, "h1", "data-q", "vip-title");
                    if (string.IsNullOrEmpty(DataResult.SellerName))
                        DataResult.SellerName = HtmlParseUtility.GetInnerHtmlFromTagName(pageSource, "h2", "class", "truncate-line seller-rating-block-name");
                    if (string.IsNullOrEmpty(DataResult.Location_PostCode))
                        DataResult.Location_PostCode = Utilities.GetBetween(pageSource, "data-testid=\"input-header-search-location\" value=\"", "\">");
                    var address = HtmlParseUtility.GetInnerHtmlFromTagName(pageSource, "span", "itemprop", "address");
                    if (string.IsNullOrEmpty(address))
                        address = HtmlParseUtility.GetInnerHtmlFromTagName(pageSource, "h4", "data-q", "ad-location");
                    var addresses = address.Split(',');
                    if(addresses.Length==2)
                    {
                        DataResult.State = addresses[1]?.Trim();
                        DataResult.City = addresses[0]?.Trim();
                    }
                    var rawAttributes = HtmlParseUtility.GetListInnerHtmlFromTagName(pageSource, "dl", "class", "attributes-group attributes-entry");
                    if (rawAttributes.Count <= 0)
                        rawAttributes = HtmlParseUtility.GetListInnerHtmlFromTagName(pageSource, "dl", "data-q", "attribute-row");
                    if (rawAttributes.Count==0 && pageSource.Contains("dl-attribute-list attribute-list"))
                    {
                        rawAttributes = HtmlParseUtility.GetListInnerHtmlFromTagName(pageSource, "div", "class", "grid-col-12 grid-col-l-6 ");
                    }
                    foreach(var attribute in rawAttributes)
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
                        if(type.Equals("Posted"))
                        {
                            DataResult.Posted = value;
                        }
                    }

                    var specifications = HtmlParseUtility.GetListInnerHtmlFromTagName(pageSource, "tr", "class", "attributes-group-row");
                    foreach(var spec in specifications)
                    {
                        var type = HtmlParseUtility.GetInnerTextFromTagName(spec, "th", "class", "attributes-group-label")?.Trim();
                        var value = HtmlParseUtility.GetInnerTextFromTagName(spec, "td", "class", "attributes-group-value")?.Trim().Replace("\n"," ");

                        if (type.Equals("Year"))
                        {
                            DataResult.MotorManufactureYear = value;
                        }
                        if (type.Equals("Body type"))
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
                        if (type.Equals("Engine size"))
                        {
                            DataResult.MotorEngineSize = value;
                        }
                        if (type.Equals("Fuel type"))
                        {
                            DataResult.MotorFuelType = value;
                        }
                        if (type.Equals("Colour"))
                        {
                            DataResult.MotorColor = value;
                        }
                        if (type.Equals("Seller type"))
                        {
                            DataResult.SellerType = value;
                        }
                        
                    }
                    DataResult.PhoneNumber = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "strong", "class", "txt-large txt-emphasis form-row-label")?.Trim();
                    if(string.IsNullOrEmpty(DataResult.PhoneNumber))
                    {
                        DataResult.PhoneNumber = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "span", "class", "txt-large txt-emphasis form-row-label")?.Trim();
                    }
                    DataResult.Description = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "p", "class", "ad-description")?.Trim();
                    DataResult.Price = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "strong", "class", "ad-price txt-xlarge txt-emphasis inline-block")?.Trim();
                    if (string.IsNullOrEmpty(DataResult.Price))
                        DataResult.Price = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "h3", "data-q", "ad-price")?.Trim();
                    DataResult.ImageUrl = HtmlParseUtility.GetAttributeValueFromTagName(pageSource, "meta", "property", "og:image", "content")?.Trim();
                    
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
