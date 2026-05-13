using UnityEngine;

public class AnimationTester : MonoBehaviour
{
    [SerializeField] private Animator animator;

    private bool isWaving = false;

    private void Update()
    {
        

        // Point
        if (Input.GetKeyDown(KeyCode.Q)) // check for key input
        {
            animator.SetTrigger("Point"); // set trigger (triggers are like auto-resetting bools that switch back after they fire)
        }

        // Laugh
        if (Input.GetKeyDown(KeyCode.W)) // check for key input
        {
            animator.SetTrigger("Laugh"); // set trigger (triggers are like auto-resetting bools that switch back after they fire)
        }

        // Run
        if (Input.GetKeyDown(KeyCode.E)) // check for key input
        {
            animator.SetTrigger("Run"); // set trigger (triggers are like auto-resetting bools that switch back after they fire)
        }

    }
}