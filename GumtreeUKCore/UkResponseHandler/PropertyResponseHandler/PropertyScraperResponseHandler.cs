using GumtreeDominatorCore;
using GumtreeDominatorCore.Interfaces;
using GumtreeDominatorCore.Utility;
using GumtreeUKCore.UKModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace GumtreeUKCore.UkResponseHandler.PropertyResponseHandler
{
    public class PropertyScraperResponseHandler : ResponseHandler
    {
        public PropertyScraperResponseHandler(IResponseParameter responeParameter) : base(responeParameter)
        {
            try
            {
                if (responeParameter?.Response == null)
                {
                    return;
                }
                var jsonresponsepcid = Utilities.GetBetween(responeParameter.Response, "window.clientData = ", ";</script>").Trim();
                if (!string.IsNullOrEmpty(responeParameter.Response))
                {
                    string pageSource = WebUtility.HtmlDecode(responeParameter.Response);
                    Task.Delay(5000);
                    DataResult.Title = HtmlParseUtility.GetInnerHtmlFromTagName(pageSource, "h1", "id", "ad-title");
                    if (string.IsNullOrEmpty(DataResult.Title))
                        DataResult.Title = HtmlParseUtility.GetInnerHtmlFromTagName(pageSource, "h1", "class", "css-1uk1gs8 e1pt9h6u3");
                    if (string.IsNullOrEmpty(DataResult.Title))
                        DataResult.Title = HtmlParseUtility.GetInnerHtmlFromTagName(pageSource, "h1", "class", "css-4rz76v e1pt9h6u6");
                    if (string.IsNullOrEmpty(DataResult.Title))
                        DataResult.Title = HtmlParseUtility.GetInnerHtmlFromTagName(pageSource, "h1", "data-q", "vip-title");
                    DataResult.SellerName = HtmlParseUtility.GetStringInnerHtmlFromClassName(pageSource, " truncate-line space-mbn");
                    if(string.IsNullOrEmpty(DataResult.SellerName))
                        DataResult.SellerName = HtmlParseUtility.GetInnerHtmlFromTagName(pageSource, "h2", "class", "truncate-line seller-rating-block-name");

                    //DataResult.Location_PostCode = Utilities.GetBetween(pageSource, "header-search-location-type-ahead\" value=\"", "\">");
                    //if(string.IsNullOrEmpty(DataResult.Location_PostCode))
                    //    DataResult.Location_PostCode = Utilities.GetBetween(pageSource, "name=\"search_location\" value=\"", "\">");

                    //if (string.IsNullOrEmpty(DataResult.Location_PostCode))
                    //{                        
                        var mainpageurl = Utilities.GetBetween(pageSource, "class=\"txt-emphasis\" href=\"", "\" data-history-back");
                    if (string.IsNullOrEmpty(mainpageurl))
                        mainpageurl = HtmlParseUtility.GetAttributeValueFromTagName(pageSource, "a", "rel", "noopener noreferrer ", "href");
                    if (mainpageurl.Contains("/") && mainpageurl.Contains("="))
                        {
                            DataResult.Location_PostCode = Regex.Split(mainpageurl, "=").Last();                            
                        }
                        else
                        {
                            DataResult.Location_PostCode = Regex.Split(mainpageurl, "/").Last();
                        }
                    //}
                    if (string.IsNullOrEmpty(DataResult.Location_PostCode))
                        DataResult.Location_PostCode = Utilities.GetBetween(pageSource, "name=\"search_location\" value=\"", "\">");
                    var address = HtmlParseUtility.GetInnerHtmlFromTagName(pageSource, "span", "itemprop", "address");
                    if (string.IsNullOrEmpty(address))
                        address = HtmlParseUtility.GetInnerHtmlFromTagName(pageSource, "h4", "itemprop", "addressLocality");
                    var addresses = address.Split(',');
                    if (addresses.Length == 2)
                    {
                        DataResult.State = addresses[1]?.Trim();
                        DataResult.City = addresses[0]?.Trim();
                    }
                    var listattributes = HtmlParseUtility.GetListInnerHtmlFromTagName(pageSource, "div", "class", "grid-col-12 grid-col-l-6 ");
                    if (listattributes.Count <= 0)
                        listattributes = HtmlParseUtility.GetListInnerHtmlFromTagName(pageSource, "div", "class", "css-89pifl elf7h8q0");
                    if (listattributes.Count <= 0)
                        listattributes = HtmlParseUtility.GetListInnerHtmlFromTagName(pageSource, "dl", "class", "css-16xsajr elf7h8q4");
                    foreach (var attribute in listattributes)
                    {
                        if (attribute.Contains("Property type"))
                        {
                            DataResult.PropertyType = Utilities.GetBetween(attribute, "<dt>Property type</dt>\n<dd>", "</dd>");
                            if(string.IsNullOrEmpty(DataResult.PropertyType))
                                DataResult.PropertyType = Utilities.GetBetween(attribute, "Property type-value\">", "</dd>");
                        }

                        if (attribute.Contains("Room type"))
                        {
                            DataResult.RoomType = Utilities.GetBetween(attribute, "<dt>Room type</dt>\n<dd>", "</dd>");
                        }
                        if (attribute.Contains("Available to couples"))
                        {
                            DataResult.Available_to_Couples = Utilities.GetBetween(attribute, "<dt>Available to couples</dt>\n<dd>", "</dd>");
                        }
                        if (attribute.Contains("Posted"))
                        {
                            DataResult.Posted = Utilities.GetBetween(attribute, "<dt>Posted</dt>\n<dd>", "</dd>");
                            if(string.IsNullOrEmpty(DataResult.Posted))
                                DataResult.Posted = Utilities.GetBetween(attribute, "Posted-value\">", "</dd>");
                        }
                        if (attribute.Contains("Seller type"))
                        {
                            DataResult.SellerType = Utilities.GetBetween(attribute, "<dt>Seller type</dt>\n<dd>", "</dd>");
                            if(string.IsNullOrEmpty(DataResult.SellerType))
                                DataResult.SellerType = Utilities.GetBetween(attribute, "Seller type-value\">", "</dd>");
                        }
                        if (attribute.Contains("Date available"))
                        {
                          DataResult.DateAvailable = Utilities.GetBetween(attribute, "<dt>Date available</dt>\n<dd>", "</dd>");
                            if(string.IsNullOrEmpty(DataResult.DateAvailable))
                                DataResult.DateAvailable = Utilities.GetBetween(attribute, "Date available-value\">", "</dd>");
                        }
                        if (attribute.Contains("Number of bedrooms"))
                        {
                            DataResult.NumberOfBeds = Utilities.GetBetween(attribute, "<dt>Number of bedrooms</dt>\n<dd>", "</dd>");
                            if(string.IsNullOrEmpty(DataResult.NumberOfBeds))
                                DataResult.NumberOfBeds = Utilities.GetBetween(attribute, "Number of bedrooms-value\">", "</dd>");
                        }
                    }  
                    DataResult.PhoneNumber = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "strong", "class", "txt-large txt-emphasis form-row-label")?.Trim();
                    if (string.IsNullOrEmpty(DataResult.PhoneNumber))
                    {
                        DataResult.PhoneNumber = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "span", "class", "txt-large txt-emphasis form-row-label")?.Trim();
                    }
                    if (string.IsNullOrEmpty(DataResult.PhoneNumber))
                        DataResult.PhoneNumber = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "h2", "class", "seller-phone-number-title")?.Trim();

                    DataResult.Description = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "p", "class", "ad-description")?.Trim();
                    if (string.IsNullOrEmpty(DataResult.Description))
                        DataResult.Description = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "p", "itemprop", "description").AsCsvData();

                    DataResult.Price = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "strong", "class", "ad-price txt-xlarge txt-emphasis inline-block")?.Trim();
                    if (string.IsNullOrEmpty(DataResult.Price))
                        DataResult.Price = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "h2", "itemprop", "price")?.Trim();
                    if (string.IsNullOrEmpty(DataResult.Price))
                        DataResult.Price = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "h3", "class", "css-sik94l e1pt9h6u2")?.Trim();
                    DataResult.ImageUrl = HtmlParseUtility.GetAttributeValueFromTagName(pageSource, "meta", "property", "og:image", "content")?.Trim();
                    
                }
                if (DataResult != null && ErrorMessage == null)
                    Success = true;

                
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
