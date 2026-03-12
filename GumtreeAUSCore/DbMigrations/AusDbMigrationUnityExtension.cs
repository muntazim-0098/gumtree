using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity;
using Unity.Extension;

namespace GumtreeAUSCore.DbMigrations
{
    public class AusDbMigrationUnityExtension : UnityContainerExtension
    {
        protected override void Initialize()
        {
            Container.RegisterSingleton<IAusAccountDbMigrations, AusAccountDbMigrations>();
            Container.RegisterSingleton<IAusCampaignDbMigrations, AusCampaignDbMigrations>();
        }
    }
}
