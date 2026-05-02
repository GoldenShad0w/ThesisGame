using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class SubmitButton : MonoBehaviour {

    [SerializeField] private GraphController graphController;
    [SerializeField] private SoundManager soundManager;

    [SerializeField] private ParticleSystem[] fireworks;
    [SerializeField] private GameObject litTown;
    [SerializeField] private GameObject unlitTown;

    [SerializeField] private GameObject nextRoundScreen;
    [SerializeField] private GameObject tradWinScreen;
    [SerializeField] private GameObject tradFailScreen;

    [SerializeField] private TMP_Text maxFlowInfoText;


    public void Start() {
        nextRoundScreen.SetActive(false);
        tradFailScreen.SetActive(false);
        tradWinScreen.SetActive(false);
        litTown.SetActive(false);
    }

    private void OnMouseDown() {

        if (GameState.interactionsBlocked) return;
        
        GameState.attempts++;
        
        if (graphController.IsGraphValid() && (graphController.GetGraphFlow() == GameState.maxFlow)) {
            // the provided solution is correct
            GameState.LogChallengeData();
            if (GameState.juicy) {
                StartCoroutine(JuicyWinSequence());
            }
            else {
                tradWinScreen.SetActive(true);
            }
        }
        else {
            // the provided solution is incorrect
            GameState.skillEstimate--;
            if (GameState.juicy) {
                StartCoroutine(JuicyFailSequence());
                
            }
            else {
                tradFailScreen.SetActive(true);
            }
        }
    }

    private IEnumerator JuicyWinSequence() {
        GameState.ToggleInteractivity();
        soundManager.PlayCorrectSound();
        yield return new WaitForSeconds(0.3f);
        
        fireworks[0].Play();
        fireworks[1].Play();
        
        litTown.SetActive(true);
        unlitTown.SetActive(false);

        yield return new WaitForSeconds(0.2f);
        
        fireworks[2].Play();
        fireworks[3].Play();

        yield return new WaitForSeconds(0.8f);
        
        ShowNextRoundScreen();
        GameState.ToggleInteractivity();
    }

    private IEnumerator JuicyFailSequence() {
        GameState.ToggleInteractivity();
        soundManager.PlayWrongSound();
        yield return new WaitForSeconds(0.3f);
        litTown.SetActive(true);
        unlitTown.SetActive(false);
        yield return new WaitForSeconds(0.1f);
        litTown.SetActive(false);
        unlitTown.SetActive(true);
        yield return new WaitForSeconds(0.1f);
        litTown.SetActive(true);
        unlitTown.SetActive(false);
        yield return new WaitForSeconds(0.1f);
        litTown.SetActive(false);
        unlitTown.SetActive(true);
        GameState.ToggleInteractivity();
    }

    public void CloseFailScreen() {
        tradFailScreen.SetActive(false);
    }

    public void ShowNextRoundScreen() {
        tradWinScreen.SetActive(false);
        nextRoundScreen.SetActive(true);
        maxFlowInfoText.text = "Max Flow was " + GameState.maxFlow;
    }

    public void NextRound() {
        GameState.skillEstimate++;

        if (!GameState.IsTimerDone()) {
            GameState.CreateNewGraph();
            graphController.ResetFlows();
            nextRoundScreen.SetActive(false);
            litTown.SetActive(false);
            unlitTown.SetActive(true);
        }
        else {
            StartCoroutine(GameState.SendData());
            SceneManager.LoadScene(2);
        }
    }

    
}
