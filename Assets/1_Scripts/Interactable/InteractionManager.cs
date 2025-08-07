using UnityEngine;
using Zenject;
using static UnityEditor.PlayerSettings;

public class InteractionManager : MonoBehaviour
{
   
    private InventoryManager _inventoryManager;
    private PlayerInteractionHandler _playerInteractionHandler; 
    private PlayerAudioController _playerAudioController;
    private PlayerAnimationContorller _playerAnimationContorller;
    private PlayerUIContorller _playerUIContorller;
    private UnitsManager _unitsManager;
    private UpgradeDeskHandler _upgradeDeskHandler;
    [Inject]
    public void Construct(InventoryManager inventoryManager, PlayerInteractionHandler playerInteractionHandler, PlayerAudioController playerAudioController,
        PlayerAnimationContorller playerAnimationContorller, PlayerUIContorller playerUIContorller, UnitsManager unitsManager, UpgradeDeskHandler upgradeDeskHandler) {

        _inventoryManager = inventoryManager;
        _playerInteractionHandler = playerInteractionHandler;
        _playerAudioController = playerAudioController;
        _playerAnimationContorller = playerAnimationContorller;
        _playerUIContorller = playerUIContorller;
        _unitsManager = unitsManager;
        _upgradeDeskHandler = upgradeDeskHandler;
         
    }
   
    private float _interactionDistance = 1.5f;
    public void ManageInteraction(int value, TypeOfItem typeOfItem,  Vector3 pos) {
        switch (typeOfItem) { 
            case TypeOfItem.Grass: {
                    _playerAudioController.PlayCutGrassSound();
                    _playerAnimationContorller.CutGrass();
                    _inventoryManager.AddGrass(value);
                    _playerUIContorller.PlayCollectAnimation(pos, typeOfItem);
                    //Add Grass to the inventory
                    break;
            }
            case TypeOfItem.Upgrade: {
                    if (Vector3.Distance(_playerInteractionHandler.transform.position, pos) > _interactionDistance)
                        break;
                    // Remove money
                    int upgrageValue = 5 * _playerInteractionHandler.ToolLvl;
                    if (_inventoryManager.Money < upgrageValue)
                        break;

                    _playerAudioController.PlayUpgradeSound();
                    _inventoryManager.SpendMoney(upgrageValue);
                    _playerInteractionHandler.UpgrageTool();
                    _playerUIContorller.PlayCollectAnimation(pos,typeOfItem);
                    _upgradeDeskHandler.ChangePrice(5 * _playerInteractionHandler.ToolLvl);
                    // Upgrade cutter
                    break;
            }
            case TypeOfItem.Casscashbox: {
                    if (Vector3.Distance(_playerInteractionHandler.transform.position, pos) > _interactionDistance)
                        break;
                    if(_unitsManager.inGameUnits.Count <=0)
                        break;

                    //Remove Grass
                    int sellValue = 50;
                    if (_inventoryManager.Grass < sellValue)
                        break;
                    _inventoryManager.SellGrass(sellValue);
                    _playerAudioController.PlayCahsBoxSound();
                    _playerUIContorller.PlayCollectAnimation(pos, typeOfItem);

                    _unitsManager.NextCustomer();
                    //Add Money
                    break;
            }
        }
        
        // Debug.Log("Interaction Manager");
   }
    //public void ManageInteraction(int value, TypeOfItem typeOfItem) {
    //    switch (typeOfItem) {
    //        case TypeOfItem.Grass: {
    //                //_playerAudioController.PlayCutGrassSound();
    //                //_playerAnimationContorller.CutGrass();
    //                //_inventoryManager.AddGrass(value);
    //                //_playerUIContorller.PlayCollectAnimation(pos, typeOfItem);
    //                ////Add Grass to the inventory
    //                break;
    //            }
    //        case TypeOfItem.Upgrade: {
    //                if (Vector3.Distance(_playerInteractionHandler.transform.position, ) > _interactionDistance)
    //                    break;
    //                // Remove money
    //                int upgrageValue = 5 * _playerInteractionHandler.ToolLvl;
    //                if (_inventoryManager.Money < upgrageValue)
    //                    break;
    //                _playerAudioController.PlayUpgradeSound();
    //                _inventoryManager.SpendMoney(upgrageValue);
    //                _playerInteractionHandler.UpgrageTool();
    //                _playerUIContorller.PlayCollectAnimation(_playerInteractionHandler.transform.position, typeOfItem);
    //                _upgradeDeskHandler.ChangePrice(5 * _playerInteractionHandler.ToolLvl);
    //                // Upgrade cutter
    //                break;
    //            }
    //        case TypeOfItem.Casscashbox: {
    //                ////Remove Grass
    //                //int sellValue = 50;
    //                //if (_inventoryManager.Grass < sellValue)
    //                //    break;
    //                //_inventoryManager.SellGrass(sellValue);
    //                //_playerAudioController.PlayCahsBoxSound();
    //                //_playerUIContorller.PlayCollectAnimation(pos, typeOfItem);
    //                ////Add Money
    //                break;
    //            }
    //    }

        // Debug.Log("Interaction Manager");
    //}
}
