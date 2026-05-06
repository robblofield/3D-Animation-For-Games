using UnityEngine;

public class AnimationTester : MonoBehaviour
{
    [SerializeField] private Animator animator;

    private bool isWaving = false;

    private void Update()
    {
        // Toggle waving on/off with a boolean
        if (Input.GetKeyDown(KeyCode.Q)) // check for key input
        {
            isWaving = !isWaving; // toggle the boolean to the opposite value

            animator.SetBool("IsWaving", isWaving); // set the boolean value on the animator
        }

        // Trigger pointing animation with a trigger
        if (Input.GetKeyDown(KeyCode.E)) // check for key input
        {
            animator.SetTrigger("Point"); // set trigger (triggers are like auto-resetting bools that switch back after they fire)
        }

        // Think about what types of actions would be bools or triggers?

        // As an extension you could use a value instead and transition when a value reaches a given threshold
    }
}