using GumtreeDominatorCore;
using GumtreeDominatorCore.Enums;
using GumtreeUKCore.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeUKCore.UKUtility
{
   
    public class UkInitialize
    {
        private static Dictionary<ActivityType, IUkBaseFactory> UkRegisteredModules { get; } =
            new Dictionary<ActivityType, IUkBaseFactory>();

        public static void UkModulesRegister(ActivityType moduleName, IUkBaseFactory ukBaseFactory)
        {
            try
            {
                if (UkRegisteredModules.ContainsKey(moduleName))
                    return;

               UkRegisteredModules.Add(moduleName, ukBaseFactory);
            }
            catch (ArgumentException ex)
            {
                ex.DebugLog();
            }
            catch (Exception ex)
            {
                ex.DebugLog();
            }
        }

        public static IUkBaseFactory GetModuleLibrary(ActivityType moduleName)
        {
            return UkRegisteredModules.ContainsKey(moduleName) ? UkRegisteredModules[moduleName] : null;
        }
    }
}
