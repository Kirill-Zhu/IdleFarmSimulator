using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerAudioController : MonoBehaviour
{
    [SerializeField] private AudioClip _swingClip;
    [SerializeField] private AudioSource _audioSource;

    [SerializeField] private List<AudioClip> _clips;// 0 cut grass,1 Upgrade,2 CashBox
   public void PlayCutGrassSound() {
        if (_audioSource.isPlaying)
            return;
        _audioSource.PlayOneShot(_clips[0]);
   }
    public void PlayUpgradeSound() {
        if (_audioSource.isPlaying)
            return;
        _audioSource.PlayOneShot(_clips[1]);
    }
    public void PlayCahsBoxSound() {
        if (_audioSource.isPlaying)
            return;
        _audioSource.PlayOneShot(_clips[2]);
    }
}
