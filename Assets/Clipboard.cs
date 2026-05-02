using System;
using UnityEngine;

public class Clipboard : MonoBehaviour {

    [SerializeField] private InfoScreen screen;

    public void OnMouseDown() {
        screen.OpenPressed();
    }
}
