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

    public class PaginationResponseHandler : ResponseHandler
    {
        public PaginationResponseHandler(IResponseParameter responeParameter) : base(responeParameter)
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
           //         var dataRegion = HtmlParseUtility.GetInnerHtmlFromTagName(pageSource, "ul", "class", "space-mbm clearfix list-listing-maxi border-t");
                    var listRawData = HtmlParseUtility.GetListAttributeFromTagName(pageSource, "a", "data-q", "search-result-anchor", "href").Skip(1).ToList();
                   
                    foreach (var data in listRawData)
                    {
                        try
                        {
                            UkData ukdata = new UkData();                            
                            ukdata.Url = "https://www.gumtree.com" + data;
                            DataList.Add(ukdata);
                           
                        }
                        catch (Exception ex)
                        {

                        }
                    }
                    var nextPage = HtmlParseUtility.GetAttributeValueFromTagName(pageSource,"a", "data-q", "pagination-forward-page", "href");
                    if(!string.IsNullOrEmpty(nextPage))
                    {
                        NextPage = "https://www.gumtree.com" + nextPage;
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
        public List<UkData> DataList { get; set; } = new List<UkData>();
    }
}
