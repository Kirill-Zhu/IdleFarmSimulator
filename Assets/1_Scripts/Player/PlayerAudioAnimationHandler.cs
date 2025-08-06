using UnityEngine;

public class PlayerAudioAnimationHandler : MonoBehaviour
{
    [SerializeField] private AudioClip _swingClip;
    private AudioSource _audioSource;
    private void Awake() {
        _audioSource = GetComponent<AudioSource>(); 
    }
    public void PlyaySwingSound() {
        _audioSource.PlayOneShot(_swingClip);
    }
}
