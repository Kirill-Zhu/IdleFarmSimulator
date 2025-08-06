using UnityEngine;
using Zenject;

public class SceneMonoIstaller : MonoInstaller<SceneMonoIstaller>
{
    [SerializeField] private PlayerInputs _playerInputs;
    [SerializeField] private InteractionManager _interactionManager;
    [SerializeField] private InventoryManager _inventoryManger;
    [SerializeField] private PlayerInteractionHandler _palyerInteractionHandler;
    [SerializeField] private PlayerAudioController _playerAudioController;
    [SerializeField] private PlayerAnimationContorller _playerAnimationContorller;
    [SerializeField] private PlayerUIContorller _playerUIContorller;
    [SerializeField] private UnitsManager _unitsManager;
    [SerializeField] private UpgradeDeskHandler _upgradeDeskHandler;
    public override void InstallBindings()
    {
        Container.BindInstance<PlayerInputs>(_playerInputs);
        Container.BindInstance<InteractionManager>(_interactionManager);
        Container.BindInstance<InventoryManager>(_inventoryManger);
        Container.BindInstance<PlayerInteractionHandler>(_palyerInteractionHandler);
        Container.BindInstance<PlayerAudioController>(_playerAudioController);
        Container.BindInstance<PlayerAnimationContorller>(_playerAnimationContorller);
        Container.BindInstance<PlayerUIContorller>(_playerUIContorller);    
        Container.BindInstance<UnitsManager>(_unitsManager);
        Container.BindInstance<UpgradeDeskHandler>(_upgradeDeskHandler);
    }
}