using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using Zenject;

public class LevelInstallers : MonoInstaller
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private TargetManager targetManager;
    [SerializeField] private CarTaxiManager carTaxiManager;
    [SerializeField] private CarPassengerState carPassengerState;
    //[SerializeField] private ObstacleManager obstacleManager;
    [SerializeField] private MoneyManager moneyManager;
    [SerializeField] private RewardManager rewardManager;
    [SerializeField] private LevelTimer levelTimer;
    
    public override void InstallBindings()
    {
        Container.Bind<GameManager>().FromInstance(gameManager).AsSingle().NonLazy();
        Container.Bind<TargetManager>().FromInstance(targetManager).AsSingle().NonLazy();
        Container.Bind<CarTaxiManager>().FromInstance(carTaxiManager).AsSingle().NonLazy();
        Container.Bind<CarPassengerState>().FromInstance(carPassengerState).AsSingle().NonLazy();
        //Container.Bind<ObstacleManager>().FromInstance(obstacleManager).AsSingle().NonLazy();
        Container.Bind<MoneyManager>().FromInstance(moneyManager).AsSingle().NonLazy();
        Container.Bind<RewardManager>().FromInstance(rewardManager).AsSingle().NonLazy();
        Container.Bind<LevelTimer>().FromInstance(levelTimer).AsSingle().NonLazy();
    }
}
