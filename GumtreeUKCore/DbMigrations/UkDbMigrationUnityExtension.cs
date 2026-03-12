using Unity;
using Unity.Extension;

namespace GumtreeUKCore.DbMigrations
{
    public class UkDbMigrationUnityExtension : UnityContainerExtension
    {
        protected override void Initialize()
        {
            Container.RegisterSingleton<IUkAccountDbMigrations, UkAccountDbMigrations>();
            Container.RegisterSingleton<IUkCampaignDbMigrations, UkCampaignDbMigrations>();
        }
    }
}
