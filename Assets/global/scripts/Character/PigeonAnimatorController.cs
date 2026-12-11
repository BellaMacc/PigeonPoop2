using UnityEngine;

public class PigeonAnimatorController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    

    private void OnEnable()
    {
        PlayerStateManager.OnStateChanged += HandleStateChange;
    }

    public void OnDisable()
    {
        PlayerStateManager.OnStateChanged -= HandleStateChange;
    }


    private void HandleStateChange(PlayerMovementState moveState)
    {
        if (moveState == PlayerMovementState.Walking)
        {
            //Debug.Log("Walking animation");
            SetGrounded(true);
        }
        if (moveState == PlayerMovementState.Flying)
        {
            //Debug.Log("Flying animation");
            SetGrounded(false);
        }
    }
    public void SetGrounded(bool isGrounded)
    {
        animator.SetBool("isGrounded", isGrounded);
    }

   
    public void Flap()

    {

       // Debug.Log("Animation Flap");
        animator.SetTrigger("FlapCalled");
    }

    
    
}
