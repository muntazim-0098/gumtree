using GumtreeDominatorCore.Interfaces;
using GumtreeDominatorCore.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeAUSCore.AusResponseHandler
{
    
    public class AusAdPostResponseHandler : ResponseHandler
    {
        public AusAdPostResponseHandler(IResponseParameter responeParameter) : base(responeParameter)
        {
            if (string.IsNullOrEmpty(responeParameter.Response))
            {
                Success = false;
                return;
            }
            if (responeParameter.Response.Contains("Congratulations!") && responeParameter.Response.Contains("Your ad has been created!"))
                Success = true;
            else
                Success = false;

            Adid= HtmlParseUtility.GetAttributeValueFromId(responeParameter.Response, "adId", "value");            
            postedurl = Utilities.GetBetween(responeParameter.Response, "data-render=\"true\" data-url=\"", "\" data-fb-app-id=");





        }

        public string Adid { get; set; }
        public string postedurl { get; set; }


    }
}
