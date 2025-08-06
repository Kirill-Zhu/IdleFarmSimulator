using UnityEngine;
using Zenject;

public class LookAtHandler : MonoBehaviour
{
    [Inject]
    private PlayerInteractionHandler _playerInteractionHandler;

    private void Update() {
        transform.rotation = Quaternion.LookRotation(_playerInteractionHandler.transform.position - transform.position);
    }
}
