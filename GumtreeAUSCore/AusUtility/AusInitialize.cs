using GumtreeAUSCore.Interface;
using GumtreeDominatorCore;
using GumtreeDominatorCore.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeAUSCore.AusUtility
{
   
    public class AusInitialize
    {
        private static Dictionary<ActivityType, IAusBaseFactory> AusRegisteredModules { get; } =
            new Dictionary<ActivityType, IAusBaseFactory>();

        public static void AusModulesRegister(ActivityType moduleName, IAusBaseFactory ausBaseFactory)
        {
            try
            {
                if (AusRegisteredModules.ContainsKey(moduleName))
                    return;

                AusRegisteredModules.Add(moduleName, ausBaseFactory);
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

        public static IAusBaseFactory GetModuleLibrary(ActivityType moduleName)
        {
            return AusRegisteredModules.ContainsKey(moduleName) ? AusRegisteredModules[moduleName] : null;
        }
    }
}
