using GumtreeDominatorCore;
using HtmlAgilityPack;
using System;
using System.Collections.Generic;

namespace GumtreeUKCore.UKUtility
{
    public class HtmlAgilityHelper
    {
        public static string GetStringInnerTextFromClassName(string response, string className)
        {
            var result = string.Empty;

            try
            {
                var htmlDoc = new HtmlDocument();
                htmlDoc.LoadHtml(response);
                var xpath = $"//*[contains(@class,'{className}')]";
                var node = htmlDoc.DocumentNode.SelectSingleNode(xpath);
                result = node.InnerText.Trim();
            }
            catch (Exception ex)
            {
                ex.DebugLog();
            }

            return result;
        }
    }
}