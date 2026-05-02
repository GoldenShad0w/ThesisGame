using TMPro;
using UnityEngine;

public class EndScreen : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] private TMP_Text idText;
    
    void Start() {
        idText.text = GameState.GetID();
    }
}
