using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GraphController : MonoBehaviour {

    [SerializeField] private PipeBehaviour[] pipes;
    [SerializeField] private JointBehaviour[] joints;
    [SerializeField] private TMP_Text[] capacities;

    [SerializeField] private SoundManager soundManager;
    [SerializeField] private TMP_Text tradFlowIncreaseText;

    private int lastLegalTotalFlow = 0;
    private int[] lastLegalFlows;

    public void Start() {
        UpdateGraph();
        tradFlowIncreaseText.gameObject.SetActive(false);
        lastLegalFlows = new int[pipes.Length];
    }

    public void Update() {
        if (GameState.juicy) {
            bool strain = false;
            bool pump = false;
            bool drip = false;

            foreach (PipeBehaviour pipe in pipes) {
                if (pipe.IsOverflowing()) {
                    drip = true;
                    break;
                }
            }

            foreach (JointBehaviour joint in joints) {
                if (joint.GetFillState() > 0) strain = true;
                if (joint.GetFillState() < 0) pump = true;
            }

            if (strain) {
                soundManager.PlayStrainSound();
            } else soundManager.StopStrainSound();
            
            if (pump) {
                soundManager.PlayPumpSound();
            } else soundManager.StopPumpSound();
            
            if (drip) {
                soundManager.PlayDrippingSound();
            } else soundManager.StopDrippingSound();
        }
    }

    public void FlowInGraphHasChanged() {
        if (IsGraphValid()) {
            int newTotalFlow = GetGraphFlow();
            if (newTotalFlow > lastLegalTotalFlow) {
                // flow was increased

                if (GameState.juicy) {
                    List<PipeBehaviour> pathComponents = new List<PipeBehaviour>();
                    for (int i = 0; i < pipes.Length; i++) {
                        if (pipes[i].GetFlow() != lastLegalFlows[i]) {
                            pathComponents.Add(pipes[i]);
                        }
                    }

                    StartCoroutine(HighlightFlowSequence(pathComponents));
                }
                else {
                    StartCoroutine(ShowFlowIncreaseText());
                }

                lastLegalTotalFlow = newTotalFlow;
                for (int i = 0; i < pipes.Length; i++) {
                    lastLegalFlows[i] = pipes[i].GetFlow();
                }
            }
        }
    }

    private IEnumerator ShowFlowIncreaseText() {
        tradFlowIncreaseText.gameObject.SetActive(true);
        yield return new WaitForSeconds(2f);
        tradFlowIncreaseText.gameObject.SetActive(false);
    }

    private IEnumerator HighlightFlowSequence(List<PipeBehaviour> changedPipes) {
        foreach (PipeBehaviour pipe in changedPipes) {
            pipe.UpdateModel(2);
        }
        soundManager.PlayFlowIncreaseSound();
        soundManager.PlayFlowIncreaseSplashSound();

        yield return new WaitForSeconds(2f);
        
        foreach (PipeBehaviour pipe in changedPipes) {
            pipe.UpdateModel(pipe.GetFlow() > 0 ? 1 : 0);
        }
    }

    public void UpdateGraph() {
        bool diff2 = GameState.difficulty > 1;
        bool diff3 = GameState.difficulty > 2;
        bool diff4 = GameState.difficulty > 3;
        
        
        pipes[3].gameObject.SetActive(diff2);
        pipes[4].gameObject.SetActive(diff2);
        joints[2].gameObject.SetActive(diff2);
        
        pipes[9].gameObject.SetActive(diff3);
        pipes[10].gameObject.SetActive(diff3);
        joints[5].gameObject.SetActive(diff3);
        
        pipes[7].gameObject.SetActive(diff4);
        pipes[8].gameObject.SetActive(diff4);
        joints[4].gameObject.SetActive(diff4);

        capacities[0].text = "/" + GameState.graph[0, 1];
        capacities[1].text = "/" + GameState.graph[1, 2];
        capacities[2].text = "/" + GameState.graph[2, 7];
        capacities[3].text = "/" + GameState.graph[0, 3];
        capacities[4].text = "/" + GameState.graph[3, 4];
        capacities[5].text = "/" + GameState.graph[4, 7];
        capacities[6].text = "/" + GameState.graph[1, 4];
        capacities[7].text = "/" + GameState.graph[0, 5];
        capacities[8].text = "/" + GameState.graph[5, 6];
        capacities[9].text = "/" + GameState.graph[1, 6];
        capacities[10].text = "/" + GameState.graph[6, 7];

        
    }

    public void ResetFlows() {
        foreach (PipeBehaviour pipe in pipes) {
            pipe.ResetFlow();
        }

        lastLegalFlows = new int[pipes.Length];
        lastLegalTotalFlow = 0;
    }
    
    public bool IsGraphValid() {
        foreach (JointBehaviour joint in joints) {
            if (joint.GetFillState() != 0) return false;
        }

        foreach (PipeBehaviour pipe in pipes) {
            if (pipe.IsOverflowing()) return false;
        }

        return true;
    }

    public int GetGraphFlow() {
        return pipes[5].GetFlow() + pipes[2].GetFlow() + pipes[10].GetFlow();
    }
}
