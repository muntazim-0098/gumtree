using GumtreeAUSCore.AusRequest;
using GumtreeDominatorCore.Interfaces;
using GumtreeDominatorCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeAUSCore.AusLibrary
{
    public interface IAusFunct
    {
        IAusHttpHelper HttpHelper { get; set; }
        IRequestParameters SetRequestHeaders(GumtreeAccountModel objgumtreeAccountModel);
    }
    public class AusFunct : IAusFunct
    {      
        public IAusHttpHelper HttpHelper { get; set; }        
        public AusFunct(IAusHttpHelper httphelper)
        {
            HttpHelper = httphelper;
        }

        public IRequestParameters SetRequestHeaders(GumtreeAccountModel objgumtreeAccountModel)
        {
            var host = string.Empty;
            var referer = string.Empty;
            var requestHeader = HttpHelper.GetRequestParameter();            
            if (requestHeader.Proxy == null)
                requestHeader.Proxy = objgumtreeAccountModel.AccountBaseModel.AccountProxy;

            requestHeader.Headers = new WebHeaderCollection
            {
                ["Host"] = host,
                ["Origin"] = referer,
                ["Accept-Language"] = "en-US,en;q=0.9",
                
            };
            requestHeader.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/86.0.4240.75 Safari/537.36";// PdConstants.UserAgent;
            requestHeader.ContentType = "application/x-www-form-urlencoded";
            requestHeader.Accept = "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.9";
            requestHeader.Referer = referer;
            requestHeader.KeepAlive = true;           

            HttpHelper.SetRequestParameter(requestHeader);
            return requestHeader;
        }
    }
}
