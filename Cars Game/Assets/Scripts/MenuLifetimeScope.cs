using UnityEngine;
using VContainer;
using VContainer.Unity;

public class MenuLifetimeScope : LifetimeScope
{
    [SerializeField] private ShopConfig shopConfig;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.Register<SaveManager>(Lifetime.Singleton);
        builder.RegisterInstance(shopConfig);

        builder.RegisterComponentInHierarchy<ShopManager>();
        builder.RegisterComponentInHierarchy<GarageSpawner>();
        builder.RegisterComponentInHierarchy<MenuCameraController>();
        builder.RegisterComponentInHierarchy<ShopUI>();
    }
}