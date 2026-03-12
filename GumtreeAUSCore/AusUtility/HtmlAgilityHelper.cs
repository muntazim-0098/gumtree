using GumtreeDominatorCore.Utility;
using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeAUSCore.AusUtility
{
    public class HtmlAgilityHelper
    {
        public static string MethodGetStringFromId(string response, string id)
        {
            var idPart = string.Empty;
            try
            {
                var htmlDoc = new HtmlDocument();
                htmlDoc.LoadHtml(response);
                idPart = htmlDoc.GetElementbyId(id).OuterHtml;
            }
            catch (Exception)
            {
                //
            }

            return idPart;
        }

        public static string MethodGetInnerStringFromId(string Response, string Id)
        {
            var IdPart = string.Empty;
            try
            {
                var htmlDoc = new HtmlDocument();
                htmlDoc.LoadHtml(Response);
                IdPart = htmlDoc.GetElementbyId(Id).InnerHtml;
            }
            catch (Exception)
            {
                //
            }

            return IdPart;
        }

        public static string GetStringInnerTextFromClassName(string Response, string ClassName,
            HtmlDocument htmlDoc = null)
        {
            var Result = string.Empty;

            try
            {
                if (htmlDoc?.Text == null)
                {
                    htmlDoc = new HtmlDocument();
                    htmlDoc.LoadHtml(Response);
                }

                var xpath = string.Format("//*[contains(@class,'{0}')]", ClassName);
                var node = htmlDoc.DocumentNode.SelectSingleNode(xpath);
                Result = node.InnerText.Trim();
            }
            catch
            {
            }

            return Result;
        }

        public static string GetStringInnerTextFromClassName(HtmlNode htmlNode, string ClassName)
        {
            var Result = string.Empty;

            try
            {
                var xpath = string.Format("//*[contains(@class,'{0}')]", ClassName);
                var node = htmlNode.SelectSingleNode(xpath);
                Result = node.InnerText.Trim();
            }
            catch
            {
            }

            return Result;
        }

        public static string GetStringFromClassName(string Response, string ClassName, HtmlDocument htmlDoc = null)
        {
            var Result = string.Empty;

            try
            {
                if (htmlDoc?.Text == null)
                {
                    htmlDoc = new HtmlDocument();
                    htmlDoc.LoadHtml(Response);
                }

                var xpath = string.Format("//*[contains(@class,'{0}')]", ClassName);
                var node = htmlDoc.DocumentNode.SelectSingleNode(xpath);
                Result = node.OuterHtml.Trim();
            }
            catch
            {
            }

            return Result;
        }

        public static string GetStringInnerHtmlFromClassName(string Response, string ClassName,
            HtmlDocument htmlDoc = null, HtmlNode htmlNode = null)
        {
            var Result = string.Empty;

            try
            {
                if (htmlDoc?.Text == null)
                {
                    htmlDoc = new HtmlDocument();
                    htmlDoc.LoadHtml(Response);
                }

                if (htmlNode == null)
                    htmlNode = htmlDoc.DocumentNode;
                var xpath = string.Format("//*[contains(@class,'{0}')]", ClassName);
                var node = htmlNode.SelectSingleNode(xpath);
                Result = node.InnerHtml.Trim();
            }
            catch
            {
            }

            return Result;
        }

        public static List<string> GetListInnerHtmlFromClassName(string Response, string ClassName,
            HtmlDocument htmlDoc = null)
        {
            var Result = new List<string>();

            try
            {
                if (htmlDoc?.Text == null)
                {
                    htmlDoc = new HtmlDocument();
                    htmlDoc.LoadHtml(Response);
                }

                var xpath = string.Format("//*[contains(@class,'{0}')]", ClassName);
                var nodes = htmlDoc.DocumentNode.SelectNodes(xpath);
                foreach (var singleNode in nodes) Result.Add(singleNode.InnerHtml);
            }
            catch
            {
            }

            return Result;
        }

        public static List<string> GetListHtmlFromClassName(string Response, string ClassName,
            HtmlDocument htmlDoc = null)
        {
            var Result = new List<string>();

            try
            {
                if (htmlDoc?.Text == null)
                {
                    htmlDoc = new HtmlDocument();
                    htmlDoc.LoadHtml(Response);
                }

                var xpath = string.Format("//*[contains(@class,'{0}')]", ClassName);
                var nodes = htmlDoc.DocumentNode.SelectNodes(xpath);
                foreach (var singleNode in nodes) Result.Add(singleNode.OuterHtml);
            }
            catch
            {
            }

            return Result;
        }

        public static List<HtmlNode> GetListNodesFromClassName(string Response, string ClassName,
            HtmlDocument htmlDoc = null)
        {
            var Result = new List<HtmlNode>();

            try
            {
                if (htmlDoc?.Text == null)
                {
                    htmlDoc = new HtmlDocument();
                    htmlDoc.LoadHtml(Response);
                }

                var xpath = string.Format("//*[contains(@class,'{0}')]", ClassName);
                var nodes = htmlDoc.DocumentNode.SelectNodes(xpath);
                foreach (var singleNode in nodes) Result.Add(singleNode);
            }
            catch
            {
            }

            return Result;
        }

        private static HtmlDocument HtmlDocument(string response, HtmlDocument htmlDoc)
        {
            if (htmlDoc?.Text == null)
            {
                htmlDoc = new HtmlDocument();
                htmlDoc.LoadHtml(response);
            }

            return htmlDoc;
        }

        public static string GetValueWithAttributeNameFromInnerHtml(string Response, string ClassName,
            string AttributeName, HtmlDocument htmlDoc = null)
        {
            var Result = string.Empty;

            try
            {
                if (htmlDoc?.Text == null)
                {
                    htmlDoc = new HtmlDocument();
                    htmlDoc.LoadHtml(Response);
                }

                var xpath = string.Format("//*[contains(@class,'{0}')]", ClassName);
                var node = htmlDoc.DocumentNode.SelectSingleNode(xpath);
                var TempResult = node.InnerHtml.Trim();
                var startString = AttributeName + "=\"";
                var endString = "\"";
                Result = Utilities.GetBetween(TempResult, startString, endString);
                Result = Result.Trim();
            }
            catch
            {
                return null;
            }

            return Result;
        }

        public static List<string> GetListValueWithAttributeNameFromInnerHtml(string Response, string ClassName,
            string AttributeName, HtmlDocument htmlDoc = null)
        {
            var Result = new List<string>();
            try
            {
                if (htmlDoc?.Text == null)
                {
                    htmlDoc = new HtmlDocument();
                    htmlDoc.LoadHtml(Response);
                }

                var startString = AttributeName + "=\"";
                var endString = "\"";
                var xpath = string.Format("//*[contains(@class,'{0}')]", ClassName);
                var nodes = htmlDoc.DocumentNode.SelectNodes(xpath);
                if (nodes != null)
                    foreach (var singleNode in nodes)
                        Result.Add(Utilities.GetBetween(singleNode.InnerHtml, startString, endString));
            }
            catch
            {
                return new List<string>();
            }

            return Result;
        }

        public static List<string> GetListValueWithAttributeNameFromClassName(string Response, string ClassName,
            string AttributeName)
        {
            var Result = new List<string>();
            try
            {
                var htmlDoc = new HtmlDocument();
                htmlDoc.LoadHtml(Response);
                var xpath = string.Format("//*[contains(@class,'{0}')]", ClassName);
                var nodes = htmlDoc.DocumentNode.SelectNodes(xpath);
                if (nodes != null)
                    foreach (var singleNode in nodes)
                        Result.Add(singleNode.Attributes[AttributeName].Value);
            }
            catch
            {
                return new List<string>();
            }

            return Result;
        }

        public static string GetStringTextFromClassName(string Response, string ClassName)
        {
            var Result = string.Empty;

            try
            {
                var htmlDoc = new HtmlDocument();
                htmlDoc.LoadHtml(Response);
                var xpath = string.Format("//*[contains(@class,'{0}')]", ClassName);
                var node = htmlDoc.DocumentNode.SelectSingleNode(xpath);
                Result = node.InnerHtml.Trim();
            }
            catch
            {
            }

            return Result;
        }
    }
}
