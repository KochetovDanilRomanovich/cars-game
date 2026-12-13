using UnityEngine;
using VContainer;
using VContainer.Unity;

public class GameLifetimeScope : LifetimeScope
{
    [SerializeField] private TrafficConfig trafficConfig;
    [SerializeField] private ShopConfig shopConfig;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterInstance(trafficConfig);
        builder.RegisterInstance(shopConfig);

        builder.Register<SaveManager>(Lifetime.Singleton);
        builder.Register<PlayerContext>(Lifetime.Singleton);

        builder.RegisterComponentInHierarchy<TrafficManager>();
        builder.RegisterComponentInHierarchy<GameManager>(); 
        builder.RegisterComponentInHierarchy<CarFactory>();  
        builder.RegisterComponentInHierarchy<GameBootstrap>(); 
        builder.RegisterComponentInHierarchy<RoadSpawner>();
        builder.RegisterComponentInHierarchy<InGameHUD>(); 
        builder.RegisterComponentInHierarchy<GameOverUI>();
        builder.RegisterComponentInHierarchy<CameraController>();
    }
}