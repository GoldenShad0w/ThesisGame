using UnityEngine;
using TMPro;

public class JointBehaviour : MonoBehaviour {

    [SerializeField] private PipeBehaviour[] incomingPipes;
    [SerializeField] private PipeBehaviour[] outgoingPipes;

    [SerializeField] private Animator animator;

    [SerializeField] private TMP_Text tradWarningOverflow;
    [SerializeField] private TMP_Text tradWarningUnderflow;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator.SetBool("Overflowing", false);
        animator.SetBool("Underflowing", false);
        tradWarningOverflow.gameObject.SetActive(false);
        tradWarningUnderflow.gameObject.SetActive(false);

        
    }
    
    

    // Update is called once per frame
    void Update() {
        int state = GetFillState();
        if (state == 1) {
            if (GameState.juicy) {
                animator.SetBool("Overflowing", true);
                animator.SetBool("Underflowing", false);
                
            } else {
                tradWarningUnderflow.gameObject.SetActive(false);
                tradWarningOverflow.gameObject.SetActive(true);
            }
        } else if (state == -1) {
            if (GameState.juicy) {
                animator.SetBool("Overflowing", false);
                animator.SetBool("Underflowing", true);
            } else {
                tradWarningUnderflow.gameObject.SetActive(true);
                tradWarningOverflow.gameObject.SetActive(false);
            }
        } else {
            animator.SetBool("Overflowing", false);
            animator.SetBool("Underflowing", false);
            tradWarningOverflow.gameObject.SetActive(false);
            tradWarningUnderflow.gameObject.SetActive(false);
        }
    }

    // 1: Overflowing, -1: Underflowing, 0: equal
    public int GetFillState() {
        int incoming = 0;
        int outgoing = 0;

        foreach (PipeBehaviour pipe in incomingPipes) {
            if (pipe.isActiveAndEnabled) {
                incoming += pipe.GetFlow();
            }
        
        }
        foreach (PipeBehaviour pipe in outgoingPipes) {
            if (pipe.isActiveAndEnabled) {
                outgoing += pipe.GetFlow();
            }
            
        }
        return incoming > outgoing ? 1 : incoming < outgoing ? -1 : 0;
    }
}
