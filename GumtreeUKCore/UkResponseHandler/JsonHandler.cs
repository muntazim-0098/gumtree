using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeUKCore.UkResponseHandler
{
    public class JsonHandler
    {
        private readonly JArray _jArray;
        private readonly JObject _jObject;

        public JsonHandler(string jsonString)
        {
            _jObject = JObject.Parse(jsonString);
        }

        public JsonHandler(JObject jObject)
        {
            _jObject = jObject;
        }

        public JsonHandler(JToken jToken)
        {
            _jObject = (JObject)jToken;
        }

        public string GetElementValue(params object[] elementsNameList)
        {
            try
            {
                var tempToken = _jObject[elementsNameList[0]];
                for (var index = 1; index < elementsNameList.Length; index++)
                    tempToken = tempToken[elementsNameList[index]];

                return tempToken == null ? "" : tempToken.ToString();
            }
            catch (Exception)
            {
                // Ignored  ex.DebugLog();
            }

            return string.Empty;
        }

        public string GetJTokenValue(JToken gotToken, params object[] elementsNameList)
        {
            var elementValue = string.Empty;
            try
            {
                for (var index = 0; index < elementsNameList.Length && gotToken != null; index++)
                {
                    if (index == elementsNameList.Length - 1)
                        return elementValue = gotToken[elementsNameList[index]].ToString();
                    gotToken = gotToken[elementsNameList[index]];
                }
            }
            catch (Exception ex)
            {
                // Ignored ex.DebugLog();
            }

            return elementValue;
        }

        public JToken GetJToken()
        {
            return _jObject;
        }

        public JToken GetJToken(params object[] elementsNameList)
        {
            try
            {
                var tempToken = _jObject[elementsNameList[0]];
                for (var index = 1; index < elementsNameList.Length && tempToken != null; index++)
                    tempToken = tempToken[elementsNameList[index]];
                return tempToken ?? new JArray();
            }
            catch (Exception)
            {
                // Ignored  ex.DebugLog();
            }

            return new JArray();
        }

        public JToken GetJTokenOfJToken(JToken gotToken, params object[] elementsNameList)
        {
            try
            {
                var returnToken = gotToken;
                foreach (var element in elementsNameList)
                {
                    if (returnToken == null) break;
                    returnToken = returnToken[element];
                }

                return returnToken ?? new JArray();
            }
            catch (Exception)
            {
                // Ignored ex.DebugLog();
            }

            return new JArray();
        }
    }
}
