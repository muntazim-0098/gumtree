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

namespace GumtreeUKCore.UkResponseHandler.PropertyResponseHandler
{
    
    public class PropertyScraperToRentResponseHandler : ResponseHandler
    {
        public PropertyScraperToRentResponseHandler(IResponseParameter responeParameter) : base(responeParameter)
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
                    DataResult.Title = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "h1", "class", "css-1uk1gs8 e1pt9h6u3");
                    if(string.IsNullOrEmpty(DataResult.Title))
                        DataResult.Title = HtmlParseUtility.GetInnerHtmlFromTagName(pageSource, "h1", "id", "ad-title");
                    if (string.IsNullOrEmpty(DataResult.Title))
                        DataResult.Title = HtmlParseUtility.GetInnerHtmlFromTagName(pageSource, "h1", "data-q", "vip-title");
                    var address = HtmlParseUtility.GetInnerHtmlFromTagName(pageSource, "span", "itemprop", "address");
                    if(string.IsNullOrEmpty(address))
                        address = HtmlParseUtility.GetInnerHtmlFromTagName(pageSource, "h4", "itemprop", "addressLocality");
                    var addresses = address.Split(',');
                    if (addresses.Length == 2)
                    {
                        DataResult.State = addresses[1]?.Trim();
                        DataResult.City = addresses[0]?.Trim();
                    }
                    var listattributes = HtmlParseUtility.GetListInnerHtmlFromTagName(pageSource, "div", "class", "grid-col-12 grid-col-l-6 ");
                    if(listattributes.Count<=0)
                    {
                        listattributes = HtmlParseUtility.GetListInnerHtmlFromTagName(pageSource, "dl", "class", "css-102laie elf7h8q2");
                    }
                    foreach (var attribute in listattributes)
                    {
                        if (attribute.Contains("Property type"))
                        {
                            DataResult.PropertyType = Utilities.GetBetween(attribute, "<dt>Property type</dt>\n<dd>", "</dd>");
                            if (string.IsNullOrEmpty(DataResult.PropertyType)){
                                DataResult.PropertyType = Utilities.GetBetween(attribute, "Property type-value\">", "</dd>"); continue;
                            }
                                
                        }
                        if (attribute.Contains("Posted"))
                        {
                            DataResult.Posted = Utilities.GetBetween(attribute, "<dt>Posted</dt>\n<dd>", "</dd>");
                            if (string.IsNullOrEmpty(DataResult.Posted)){
                                DataResult.Posted = Utilities.GetBetween(attribute, "data-q=\"Posted-value\">", "</dd>"); continue;
                            }
                        }
                        if (attribute.Contains("Seller type"))
                        {
                            DataResult.SellerType = Utilities.GetBetween(attribute, "<dt>Seller type</dt>\n<dd>", "</dd>");
                            if (string.IsNullOrEmpty(DataResult.SellerType)){
                                DataResult.SellerType = Utilities.GetBetween(attribute, "Seller type-value\">", "</dd>"); continue;
                            }
                        }
                        if (attribute.Contains("Number of bedrooms"))
                        {
                            DataResult.NumberOfBeds = Utilities.GetBetween(attribute, "<dt>Number of bedrooms</dt>\n<dd>", "</dd>");
                            if (string.IsNullOrEmpty(DataResult.NumberOfBeds)){
                                DataResult.NumberOfBeds = Utilities.GetBetween(attribute, "Number of bedrooms-value\">", "</dd>"); continue;
                            }
                                
                        }
                        if (attribute.Contains("Date available"))
                        {
                            DataResult.DateAvailable = Utilities.GetBetween(attribute, "<dt>Date available</dt>\n<dd>", "</dd>");
                            if (string.IsNullOrEmpty(DataResult.DateAvailable)){
                                DataResult.DateAvailable = Utilities.GetBetween(attribute, "Date available-value\">", "</dd>"); continue;
                            }
                                
                        }
                    }
                    DataResult.PhoneNumber = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "strong", "class", "txt-large txt-emphasis form-row-label")?.Trim();
                    if (string.IsNullOrEmpty(DataResult.PhoneNumber))
                        DataResult.PhoneNumber = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "span", "class", "txt-large txt-emphasis form-row-label")?.Trim();
                    if(string.IsNullOrEmpty(DataResult.PhoneNumber))
                        DataResult.PhoneNumber = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "h2", "class", "seller-phone-number-title")?.Trim();

                    DataResult.Description = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "p", "class", "ad-description")?.Trim().AsCsvData();
                    if(string.IsNullOrEmpty(DataResult.Description))
                        DataResult.Description = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "p", "itemprop", "description")?.Trim().AsCsvData();

                    DataResult.Price = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "strong", "class", "ad-price txt-xlarge txt-emphasis inline-block")?.Trim();
                    if(string.IsNullOrEmpty(DataResult.Price))
                        DataResult.Price = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "h2", "itemprop", "price")?.Trim();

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
