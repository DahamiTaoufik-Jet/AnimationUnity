using UnityEngine;
using UnityEngine.InputSystem;
public class animationScript : MonoBehaviour
{
    Animator animator;
    public InputActionAsset actions;
    public InputAction forward;
    public InputAction sprint;
    void Start()
    {
        animator = GetComponent<Animator>();
        forward = actions.FindAction("Player/Forward");
        sprint = actions.FindAction("Player/Sprint");
        forward.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        AnimationsOnInput();
    }

    private void AnimationsOnInput()
    {
        if (forward.IsPressed())
        {
            animator.SetBool("isWalking", true);
        }
        else
        {
            animator.SetBool("isWalking", false);
        }

        if (sprint.IsPressed())
        {
            animator.SetBool("isRunning", true);
        }
        else
        {
            animator.SetBool("isRunning", false);
        }
    }
}
