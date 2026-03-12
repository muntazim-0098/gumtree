using GumtreeDominatorCore.Enums;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeUKCore.UKUtility
{
    public static class UkStaticClass
    {
        //    public static UkElements GetTdElementByActivityType(this ActivityType actType)
        //    {
        //        if (actType == ActivityType.Like || actType == ActivityType.Comment || actType == ActivityType.Reblog)

        //            return UkElements.Post;
        //        if (actType == ActivityType.Follow || actType == ActivityType.BroadcastMessages)
        //            return UkElements.Users;
        //        //else if (actType == ActivityType.Unfollow)
        //        //{
        //        //    return TdElements.Unfollow;
        //        //}

        //        return UkElements.None;
        //    }

        //    /// <summary>
        //    ///     Get a deleting query from the list of QueryContent Just by comparing the another QueryContent with any of the list
        //    /// </summary>
        //    /// <param name="queryList">The list of QueryContent</param>
        //    /// <param name="queryToDelete">the another QueryContent to compare</param>
        //    /// <returns></returns>
        //    public static QueryContent GetDeletingQuery(this ObservableCollection<QueryContent> queryList,
        //        QueryContent queryToDelete)
        //    {
        //        return queryList.FirstOrDefault(x =>
        //            x.Content.QueryType == queryToDelete.Content.QueryType &&
        //            x.Content.QueryValue == queryToDelete.Content.QueryValue);
        //    }
        //}
        //public enum UkElements
        //{
        //    Users,
        //    Post,
        //    Unfollow,
        //    None
        //}
    }
}
