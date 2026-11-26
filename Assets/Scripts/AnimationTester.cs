using UnityEngine;
using UnityEngine.InputSystem;

public class AnimationTester : MonoBehaviour
{
    [SerializeField] private Animator animator;

    [SerializeField] private InputActionReference waveAction;
    [SerializeField] private InputActionReference pointAction;

    private bool isWaving = false;

    private void OnEnable()
    {
        waveAction.action.Enable();
        pointAction.action.Enable();
    }

    private void OnDisable()
    {
        waveAction.action.Disable();
        pointAction.action.Disable();
    }

    private void Update()
    {
        // Toggle waving on/off with a boolean
        if (waveAction.action.WasPressedThisFrame())
        {
            isWaving = !isWaving; // toggle the boolean to the opposite value

            animator.SetBool("IsWaving", isWaving);
        }

        // Trigger pointing animation with a trigger
        if (pointAction.action.WasPressedThisFrame())
        {
            animator.SetTrigger("Point");
        }

        // Think about what types of actions would be bools or triggers?

        // As an extension you could use a value instead and
        // transition when a value reaches a given threshold.
    }
}