using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GumtreeDominatorCore.Interfaces;
using GumtreeDominatorCore.Utility;

namespace GumtreeUKCore.UkResponseHandler
{
    public class AdPostResponseHandler : ResponseHandler
    {
        public AdPostResponseHandler(IResponseParameter responeParameter) : base(responeParameter)
        {
            if (string.IsNullOrEmpty(responeParameter.Response))
            {
                Success = false;
                return;
            }
            if (responeParameter.Response.Contains("Thanks for posting your ad"))
                Success = true;
            else
                Success = false;

            Adid = Utilities.GetBetween(responeParameter.Response, "(Ad ID: <strong>", "</strong>)");
            postedurl = Utilities.GetBetween(responeParameter.Response, "it will be available to view <a href=\"", "\">here</a>.");
        }

        public string Adid { get; set; }
        public string postedurl { get; set; }


    }
}
