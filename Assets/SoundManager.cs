using UnityEngine;

public class SoundManager : MonoBehaviour {
    [SerializeField] private AudioSource[] sounds;

    public void PlayButtonPressed() {
        if (!sounds[0].isPlaying) {
            sounds[0].Play();
        }
    }
    
    public void PlayDrippingSound() {
        if (!sounds[1].isPlaying) {
            sounds[1].Play();
        }
    }
    
    public void PlayStrainSound() {
        if (!sounds[2].isPlaying) {
            sounds[2].Play();
        }
    }
    
    public void PlayPumpSound() {
        if (!sounds[3].isPlaying) {
            sounds[3].Play();
        }
    }
    
    public void PlayCorrectSound() {
        if (!sounds[4].isPlaying) {
            sounds[4].Play();
        }
    }
    
    public void PlayWrongSound() {
        sounds[5].Play();
    }
    
    public void PlayFlowIncreaseSound() {
        sounds[6].Play();
    }
    
    public void PlayFlowIncreaseSplashSound() {
        sounds[7].Play();
    }
    
    public void StopButtonPressed() {
        if (!sounds[0].isPlaying) {
            sounds[0].Play();
        }
    }
    
    public void StopDrippingSound() {
        if (sounds[1].isPlaying) {
            sounds[1].Stop();
        }
    }
    
    public void StopStrainSound() {
        if (sounds[2].isPlaying) {
            sounds[2].Stop();
        }
    }
    
    public void StopPumpSound() {
        if (sounds[3].isPlaying) {
            sounds[3].Stop();
        }
    }
    
    public void StopCorrectSound() {
        if (sounds[4].isPlaying) {
            sounds[4].Stop();
        }
    }
    
    public void StopWrongSound() {
        if (sounds[5].isPlaying) {
            sounds[5].Stop();
        }
    }
}
