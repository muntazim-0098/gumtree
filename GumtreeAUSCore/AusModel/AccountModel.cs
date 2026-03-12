using GumtreeDominatorCore;
using GumtreeDominatorCore.Models;
using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeAUSCore.AusModel
{
    [ProtoContract]
    public class AccountModel
    {
        public Dictionary<string, Dictionary<string, string>> Experiments =
            new Dictionary<string, Dictionary<string, string>>();

        public AccountModel(GumtreeAccountModel gumtreeAccountModel)
        {
            GumtreeAccountModel = gumtreeAccountModel;

            try
            {
                // this._GumtreeAccountModel.ModulePrivateDetails = (Newtonsoft.Json.JsonConvert.SerializeObject(this));
            }
            catch (Exception ex)
            {
                ex.DebugLog();
            }
        }

        public GumtreeAccountModel GumtreeAccountModel { get; set; }

        //public List<TumblrUser> LstFollowings { get; set; }

        //public List<TumblrPost> LstPost { get; set; }

        public string TumblrFormKey { get; set; }


        public int BlogCount { get; set; }

        public int FollowersCount
        {
            get
            {
                var value = GumtreeAccountModel?.GetModulePrivateDetailsValue();
                return string.IsNullOrEmpty(value) ? 0 : int.Parse(value);
            }
            set => GumtreeAccountModel?.SetModulePrivateDetailsValue(value);
        }

        public int FollowingCount
        {
            get
            {
                var value = GumtreeAccountModel?.GetModulePrivateDetailsValue();
                return string.IsNullOrEmpty(value) ? 0 : int.Parse(value);
            }
            set => GumtreeAccountModel?.SetModulePrivateDetailsValue(value);
        }

        public int PostsCount
        {
            get
            {
                var value = GumtreeAccountModel?.GetModulePrivateDetailsValue();
                return string.IsNullOrEmpty(value) ? 0 : int.Parse(value);
            }
            set => GumtreeAccountModel?.SetModulePrivateDetailsValue(value);
        }

        //public List<InstagramUser> LstFollowings { get; set; } = new List<InstagramUser>();

        //public List<UserInfoDetailed> LstFollowers { get; set; } = new List<UserInfoDetailed>();
    }
}
