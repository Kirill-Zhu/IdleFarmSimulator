
using UnityEngine;
using System.Collections.Generic;
using System;
public class PlayerInteractionHandler : MonoBehaviour
{
    
    [SerializeField] private BoxCollider _boxCollider;
    [SerializeField] private GameObject _rangeOfTollGraphicsEffect;
    [SerializeField] private GameObject _toolVisual;

    public int ToolLvl=> _toolLvl;
    private int _toolLvl = 1;
    private float _timeToReinteract = 1f;
    [SerializeField] private float _timer;
    public void UpgrageTool() {
        _toolLvl++;
        Vector3 size = new Vector3(0.5f, 0.5f, 0.5f);
        _toolVisual.transform.localScale += size;
        size.y = 0;
        _boxCollider.size += size;
        _rangeOfTollGraphicsEffect.transform.localScale += size;
    }
    private void Update() {
        _timer += Time.deltaTime;
    }
    private void OnTriggerStay(Collider other) {
       
        if (_timer < _timeToReinteract)
            return;
        MonoBehaviour[] monobes = other.GetComponentsInChildren<MonoBehaviour>();
        List<IInteractable> interactables = new List<IInteractable>();
        foreach (MonoBehaviour monob in monobes) {
            if (monob is IInteractable) {
                interactables.Add(monob as IInteractable);
            }
        }
        foreach (var interactable in interactables) {
            Type type = interactable.GetType();
            if (type != typeof(Grass)) {
                interactable.Interact();
                _timer = 0;
            } 
        }
    }
    private void OnTriggerEnter(Collider other) {
        
        MonoBehaviour[] monobes = other.GetComponentsInChildren<MonoBehaviour>();
        List<IInteractable> interactables = new List<IInteractable> ();
        foreach(MonoBehaviour monob in monobes) {
            if(monob is IInteractable) {
                interactables.Add(monob as IInteractable);
            }
        }
        foreach (var interactable in interactables) {
            interactable.Interact();
            _timer = 0;
        }
    }

    
}
