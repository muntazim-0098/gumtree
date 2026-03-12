using GumtreeDominatorCore.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeUKCore.UkResponseHandler
{
    public class MainPageResponseHandler : ResponseHandler
    {
        protected new readonly IResponseParameter Response;

        public MainPageResponseHandler(IResponseParameter responseParameter) : base(responseParameter)
        {
            try
            {
                Response = base.Response;
                if (responseParameter.Response.Contains("userLoggedIn: true")|| responseParameter.Response.Contains("loggedIn\": true"))
                {
                    try
                    {
                        
                    }
                    catch (Exception)
                    {
                        // ignored
                    }

                    Success = true;
                }
                else
                {
                    Success = false;
                }
            }
            catch (Exception e)
            {
            }
        }

      
    }
}
