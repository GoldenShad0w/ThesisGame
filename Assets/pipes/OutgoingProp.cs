using UnityEngine;

public class OutgoingProp : MonoBehaviour {

    [SerializeField] private PipeBehaviour[] sinkFeedingPipes;

    [SerializeField] private GameObject empty;
    [SerializeField] private GameObject full;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        empty.SetActive(true);
        full.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        foreach (PipeBehaviour pipe in sinkFeedingPipes) {
            if (pipe.GetFlow() > 0) {
                full.SetActive(true);
                empty.SetActive(false);
                return;
            }
        }
        empty.SetActive(true);
        full.SetActive(false);
    }
}
