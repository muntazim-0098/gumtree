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

namespace GumtreeAUSCore.AusResponseHandler.PaginationResponseHandler
{
    
    public class HomeAndGardenScraperPaginationResponseHandler : ResponseHandler
    {
        public HomeAndGardenScraperPaginationResponseHandler(IResponseParameter responeParameter) : base(responeParameter)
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
                    var listRawData = HtmlParseUtility.GetListAttributeFromTagName(pageSource, "a", "class", "user-ad-row-new-design user-ad-row-new-design--featured-or-premium link link--base-color-inherit link--hover-color-none link--no-underline", "href");
                    if(listRawData.Count<=0)
                     listRawData = HtmlParseUtility.GetListAttributeFromTagName(pageSource, "a", "class", "user-ad-square-new-design user-ad-row-new-design--featured-or-premium link link--base-color-inherit link--hover-color-none link--no-underline", "href");
                    if (listRawData.Count <= 0)
                    {
                        listRawData = HtmlParseUtility.GetListAttributeFromTagName(pageSource, "a", "class", "user-ad-row-new-design link link--base-color-inherit link--hover-color-none link--no-underline", "href");
                        if (listRawData.Count <= 0)
                        {
                            listRawData = HtmlParseUtility.GetListAttributeFromTagName(pageSource, "a", "class", "user-ad-row-new-design user-ad-row-new-design--featured-or-premium user-ad-row-new-design--cars-category link link--base-color-inherit link--hover-color-none link--no-underline", "href");

                        }
                    }

                    foreach (var data in listRawData)
                    {
                        try
                        {
                            AusData ausdata = new AusData();                            
                            ausdata.Url = "https://www.gumtree.com.au" + data;
                            DataList.Add(ausdata);
                            
                        }
                        catch (Exception ex)
                        {

                        }
                    }

                    var nextPage = HtmlParseUtility.GetAttributeValueFromTagName(pageSource, "a", "class", "page-number-navigation__link page-number-navigation__link-next link link--base-color-primary link--hover-color-none link--no-underline", "href");
                    if (!string.IsNullOrEmpty(nextPage))
                    {
                        NextPage = nextPage;
                    }
                }
            }
            catch (Exception ex)
            {
                ex.DebugLog();
            }



        }

        public string ErrorMessage { get; set; }
        public string NextPage { get; set; } = string.Empty;
        public List<AusData> DataList { get; set; } = new List<AusData>();
    }
}
