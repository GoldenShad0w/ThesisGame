using UnityEngine;

public class InfoScreen : MonoBehaviour {

    [SerializeField] private GameObject screen;

    [SerializeField] private SoundManager soundManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        screen.SetActive(true);
    }

    public void ClosePressed() {
        screen.SetActive(false);
        soundManager.PlayButtonPressed();
    }

    public void OpenPressed() {
        
        if (GameState.interactionsBlocked) return;
        
        screen.SetActive(true);
        soundManager.PlayButtonPressed();
    }
}
