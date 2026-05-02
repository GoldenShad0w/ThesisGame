using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuBehaviour : MonoBehaviour {
    [SerializeField] private GameObject main;
    [SerializeField] private GameObject selection;
    [SerializeField] private GameObject audioPrompt;

    [SerializeField] private AudioSource pressSound;
    

    void Start() {
        main.SetActive(true);
        selection.SetActive(false);
    }
    
    public void Quit() {
        Application.Quit();
        Debug.Log("Quit game");
    }

    public void Play() {
        pressSound.PlayOneShot(pressSound.clip);
        int r = RandomNumberGenerator.GetInt32(0, 2);
        if (r == 0) {
            PressedA();
        }
        else {
            PressedB();
        }
    
    }

    public void PressedA() {
        pressSound.PlayOneShot(pressSound.clip);
        main.SetActive(false);
        audioPrompt.SetActive(true);
    }
    
    public void PressedB() {
        pressSound.PlayOneShot(pressSound.clip);
        SceneManager.LoadScene(1);
        GameState.juicy = false;
        GameState.CreateNewGraph();
        GameState.StartTimer();
    }

    public void StartJuicy() {
        pressSound.PlayOneShot(pressSound.clip);
        SceneManager.LoadScene(1);
        GameState.juicy = true;
        GameState.CreateNewGraph();
        GameState.StartTimer();
    }
}
