using GumtreeDominatorCore.Interfaces;
using Newtonsoft.Json.Linq;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeUKCore.UkResponseHandler
{
    public class ResponseHandler
    {
        protected readonly ILogger Logger = LogManager.GetLogger(nameof(UkResponseHandler));
        protected readonly JObject RespJ;
        protected readonly IResponseParameter Response;

        public ResponseHandler(IResponseParameter responeParameter)
        {
            Success = responeParameter.Response.Contains("userLoggedIn: true");
            if (!Success)
                Success = responeParameter.Response.Contains("loggedIn\": true");
            if (!Success)
                Success = responeParameter.Response.Contains("user-menu-button-label");
            if (!Success)
                Success = responeParameter.Response.Contains("user-menu-link-logout");
        }
        

        public bool Success { get; protected set; }

        public override string ToString()
        {
            if (!string.IsNullOrEmpty(Response.Response))
                return Response.Response;
            return string.Empty;
        }

        public class UKIssue
        {
            public bool ChangeStatus { get; set; }

            public string Message { get; set; }
        }
    }
}
