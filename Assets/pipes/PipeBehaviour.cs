using System;
using UnityEngine;
using TMPro;

public class PipeBehaviour : MonoBehaviour
{

    [SerializeField] private TMP_InputField inputField;

    [SerializeField] private GameObject emptyPipe;
    [SerializeField] private GameObject filledPipe;
    [SerializeField] private GameObject highlitPipe;

    [SerializeField] private ParticleSystem particle;
    [SerializeField] private TMP_Text capacity;

    [SerializeField] private TMP_Text tradWarning;

    [SerializeField] private GraphController controller;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inputField.onValueChanged.AddListener(OnValueChanged);
        UpdateModel(0);
        particle.Stop();
        tradWarning.gameObject.SetActive(false);
    }

    private void Update() {
        inputField.interactable = !GameState.interactionsBlocked;
    }


    public int GetFlow() {
        if (String.IsNullOrEmpty(inputField.text)) return 0;
        int number = 0;
        int.TryParse(inputField.text, out number);
        return number;
    }

    void OnValueChanged(string value)
    {
        UpdateModel(GetFlow() > 0 ? 1 : 0);    
        
        if (IsOverflowing()) {
            if (GameState.juicy)
            {
                if (!particle.isPlaying) particle.Play();
            } else {
                tradWarning.gameObject.SetActive(true);
            }
        } else {
            if (particle.isPlaying) particle.Stop();
            tradWarning.gameObject.SetActive(false);
        }
        
        controller.FlowInGraphHasChanged();
    }

    public bool IsOverflowing() {
        int.TryParse(capacity.text[1].ToString(), out int cap);
        return GetFlow() > cap;
    }

    public void ResetFlow() {
        inputField.text = "";
        particle.Stop();
        tradWarning.gameObject.SetActive(false);
    }

    public void UpdateModel(int i)
    {
        emptyPipe.SetActive(i == 0);
        filledPipe.SetActive(i == 1);
        highlitPipe.SetActive(i == 2);

    }
}
