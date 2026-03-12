using GumtreeDominatorCore.Interfaces;
using Newtonsoft.Json.Linq;
using NLog;

namespace GumtreeAUSCore.AusResponseHandler
{
    public class ResponseHandler
    {
        protected readonly ILogger Logger = LogManager.GetLogger(nameof(AusResponseHandler));
        protected readonly JObject RespJ;
        protected readonly IResponseParameter Response;

        public ResponseHandler(IResponseParameter responeParameter)
        {
            Success = responeParameter.Response.Contains("signInSuccess\":false");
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
