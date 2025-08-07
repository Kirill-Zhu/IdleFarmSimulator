using System.Collections.Generic;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    [SerializeField] private List<AudioClip> _musicTracks; 
    [SerializeField] private AudioSource _audioSource;  
    [SerializeField] private int currentTrackIndex = 0;

    void Start() {
        if (_musicTracks.Count > 0) {
            PlayTrack(currentTrackIndex);
        }
    }

    public void PlayTrack(int index) {
        if (index >= 0 && index < _musicTracks.Count) {
            _audioSource.clip = _musicTracks[index];
            _audioSource.Play();
            currentTrackIndex = index;
            // Optionally, update UI to display current track name
        }
    }

    public void PlayNextTrack() {
        currentTrackIndex = (currentTrackIndex + 1) % _musicTracks.Count;
        PlayTrack(currentTrackIndex);
    }

    public void PlayPreviousTrack() {
        currentTrackIndex = (currentTrackIndex - 1 + _musicTracks.Count) % _musicTracks.Count;
        PlayTrack(currentTrackIndex);
    }


    void Update() {
       
        if (!_audioSource.isPlaying && _audioSource.loop == false) {
            PlayNextTrack();
        }
    }

}
