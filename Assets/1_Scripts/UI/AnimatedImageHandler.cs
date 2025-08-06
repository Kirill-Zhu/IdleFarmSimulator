using UnityEngine;
using Zenject;

public class AnimatedImageHandler : MonoBehaviour
{
    private float _liveTime = 1;
    private float _timer = 0;

    private void OnEnable() {
        _timer = 0;
    }
    private void Update() {
        _timer += Time.deltaTime;
        if ( _timer > _liveTime )
            gameObject.SetActive( false );
    }

}
