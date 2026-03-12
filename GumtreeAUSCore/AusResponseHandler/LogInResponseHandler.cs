using GumtreeDominatorCore;
using GumtreeDominatorCore.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeAUSCore.AusResponseHandler
{
   public class LogInResponseHandler : MainPageResponseHandler
    {
        public LogInResponseHandler(IResponseParameter responseParameter) : base(responseParameter)
        {
            try
            {

            }
            catch (Exception e)
            {
                e.DebugLog();
            }
        }
    }
}
