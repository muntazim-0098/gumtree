using GumtreeDominatorCore;
using GumtreeDominatorCore.Interfaces;
using GumtreeDominatorCore.Utility;
using GumtreeUKCore.UKModel;
using System;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;

namespace GumtreeUKCore.UkResponseHandler
{
    public class SaleScraperResponseHandler : ResponseHandler
    {
        public SaleScraperResponseHandler(IResponseParameter responeParameter) : base(responeParameter)
        {
            try
            {
                if (responeParameter?.Response == null)
                {
                    return;
                }
                if (responeParameter.Response.Contains("Sorry, the ad you are looking for is no longer available. Please see similar ads below."))
                {
                    ErrorMessage = "Sorry, the ad you are looking for is no longer available";
                    return;
                }
                if (!string.IsNullOrEmpty(responeParameter.Response))
                {
                    string pageSource = WebUtility.HtmlDecode(responeParameter.Response);
                    DataResult.Title = HtmlParseUtility.GetInnerHtmlFromTagName(pageSource, "h1", "id", "ad-title");
                    if (string.IsNullOrEmpty(DataResult.Title))
                        DataResult.Title = HtmlParseUtility.GetInnerHtmlFromTagName(pageSource, "h1", "data-q", "vip-title");
                    DataResult.SellerName = HtmlParseUtility.GetStringInnerHtmlFromClassName(pageSource, " truncate-line space-mbn");
                    if (string.IsNullOrEmpty(DataResult.SellerName))
                        DataResult.SellerName = HtmlParseUtility.GetInnerHtmlFromTagName(pageSource, "h2", "class", "truncate-line seller-rating-block-name");
                    //DataResult.Location_PostCode = Utilities.GetBetween(pageSource, "\"outcode\":\"", "\"");
                    //if (string.IsNullOrEmpty(DataResult.Location_PostCode))
                    //    DataResult.Location_PostCode = Utilities.GetBetween(pageSource, "name=\"search_location\" value=\"", "\">");

                    //if (string.IsNullOrEmpty(DataResult.Location_PostCode))
                    //{
                        var mainpageurl = Utilities.GetBetween(pageSource, "class=\"txt-emphasis\" href=\"", "\" data-history-back");
                        if(string.IsNullOrEmpty(mainpageurl))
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
                    if (string.IsNullOrEmpty(DataResult.Location_PostCode))
                        DataResult.Location_PostCode = Utilities.GetBetween(pageSource, "data-testid=\"input-header-search-location\" value=\"", "\">");
                    var address = HtmlParseUtility.GetInnerHtmlFromTagName(pageSource, "span", "itemprop", "address");
                    if(string.IsNullOrEmpty(address))
                        address = HtmlParseUtility.GetInnerHtmlFromTagName(pageSource, "h4", "itemprop", "addressLocality");
                    if (string.IsNullOrEmpty(address))
                        address = HtmlParseUtility.GetInnerHtmlFromTagName(pageSource, "h4", "data-q", "ad-location");
                    var addresses = address.Split(',');
                    if (addresses.Length == 2)
                    {
                        DataResult.State = addresses[1]?.Trim();
                        DataResult.City = addresses[0]?.Trim();
                    }
                    var listattributes = HtmlParseUtility.GetListInnerHtmlFromTagName(pageSource, "div", "class", "grid-col-12 grid-col-l-6 ");
                    if(listattributes.Count<=0)
                        listattributes = HtmlParseUtility.GetListInnerHtmlFromTagName(pageSource, "dl", "data-q", "attribute-row");
                
                    foreach (var attribute in listattributes)
                    {
                        
                        if (attribute.Contains("Posted"))
                        {
                            DataResult.Posted = Utilities.GetBetween(attribute, "<dt>Posted</dt>\n<dd>", "</dd>").Trim();
                            if(string.IsNullOrEmpty(DataResult.Posted))
                                DataResult.Posted = Utilities.GetBetween(attribute, "data-q=\"Posted-value\">", "</dd>").Trim();
                        }
                    }
                    DataResult.PhoneNumber = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "strong", "class", "txt-large txt-emphasis form-row-label")?.Trim();
                    if (string.IsNullOrEmpty(DataResult.PhoneNumber))
                        DataResult.PhoneNumber = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "span", "class", "txt-large txt-emphasis form-row-label")?.Trim();
                    
                    if (string.IsNullOrEmpty(DataResult.PhoneNumber))
                        DataResult.PhoneNumber = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "h2", "class", "seller-phone-number-title")?.Trim();

                    DataResult.Description = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "p", "class", "ad-description");
                    if (string.IsNullOrEmpty(DataResult.Description))
                        DataResult.Description = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "p", "itemprop", "description").AsCsvData();

                    DataResult.Price = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "strong", "class", "ad-price txt-xlarge txt-emphasis inline-block")?.Trim();
                    if(string.IsNullOrEmpty(DataResult.Price))
                        DataResult.Price = HtmlParseUtility.GetInnerTextFromTagName(pageSource, "h2", "itemprop", "price")?.Trim();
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
