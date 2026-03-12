using GumtreeDominatorCore.Interfaces;
using GumtreeDominatorCore.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeUKCore.UkRequest
{
    public interface IUkHttpHelper : IHttpHelper
    {
    }

    public class UkHttpHelper : HttpHelper, IUkHttpHelper
    {
        // public TumblrRequestParameter TumblrRequestparameter { get; set; }


        

        //public TumblrHttpHelper(TumblrRequestParameter tumblrRequestParameter) : base(tumblrRequestParameter)
        //{
        //    try
        //    {
        //        TumblrRequestparameter = tumblrRequestParameter;
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.DebugLog();
        //    }
        //}

        public string TumblrSecurityKey { get; set; }


        protected override IResponseParameter GetReponse(HttpWebResponse webResponse)
        {
            var response = base.GetReponse(webResponse);
            
            return response;
        }

        public IRequestParameters SeRequestParameters()
        {
            RequestParameters.Headers.Remove("X-tumblr-puppies");
            if (string.IsNullOrEmpty(TumblrSecurityKey)) return RequestParameters;
            RequestParameters.AddHeader("X-tumblr-puppies", TumblrSecurityKey);
            return RequestParameters;
        }
    }
}
