using UnityEngine;
using Zenject;

public class InteractableItem : MonoBehaviour, IInteractable {
    
    [SerializeField] private TypeOfItem _typeOfItem;
    [SerializeField] private int _interactionValue = 1;

    [Inject]
    private InteractionManager _interactionManager;

    private Grass _grass;
    private void Awake() {
        _grass = GetComponent<Grass>();
    }
    public void Interact() {
        switch (_typeOfItem) {
            case TypeOfItem.Grass: {
                    //Cut Grass
                    if (!_grass.CanCut())
                        break;

                    _interactionManager.ManageInteraction(_grass.GetValue(), _typeOfItem, transform.position);
                    _grass?.CutGrass();
                    break;
            }
            case TypeOfItem.Upgrade: {
                    _interactionManager.ManageInteraction(_interactionValue, _typeOfItem, transform.position);
                    break;
            }
            case TypeOfItem.Casscashbox: {
                    _interactionManager.ManageInteraction(_interactionValue, _typeOfItem, transform.position);
                    //  Debug.Log("Interaction with " + _typeOfItem.ToString());
                    break;
            }
        }
    }
}
public interface IInteractable {
   
    public void Interact() {

    }
}
public enum TypeOfItem {
    Grass = 0,
    Upgrade = 1,
    Casscashbox = 2,
}