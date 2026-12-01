using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerVisuals : MonoBehaviour
{
    public Animator animator;
    public SpriteRenderer bodyRenderer;
    public PlayerController playerController;

    /*    private readonly int isWalkingHash = Animator.StringToHash("IsWalking");
        private readonly int isGroundedHash = Animator.StringToHash("IsGrounded");
        private readonly int dieParamHash = Animator.StringToHash("Die");*/

    private readonly int idleStateHash = Animator.StringToHash("Idle");
    private readonly int walkingStateHash = Animator.StringToHash("Walking");
    private readonly int jumpingStateHash = Animator.StringToHash("Jumping");
    private readonly int deathStateHash = Animator.StringToHash("Death");

    void Update()
    {
        /*animator.SetBool(isWalkingHash, playerController.IsWalking());
        animator.SetBool(isGroundedHash, playerController.IsGrounded());

        if (Keyboard.current.kKey.wasPressedThisFrame)
        {
            animator.SetTrigger(dieParamHash);
        }*/

        switch (playerController.GetFacingDirection())
        {
            case PlayerController.FacingDirection.left:
                bodyRenderer.flipX = true;
                break;
            case PlayerController.FacingDirection.right:
                bodyRenderer.flipX = false;
                break;
        }
    }

    private void UpdateAnimatorState()
    {
        switch (playerController.CurrentState)
        {
            case PlayerController.CharacterState.idle:
                animator.Play(idleStateHash);
                break;
            case PlayerController.CharacterState.walking:
                animator.Play(walkingStateHash);
                break;
            case PlayerController.CharacterState.jumping:
                animator.Play(jumpingStateHash);
                break;
            case PlayerController.CharacterState.dead:
                animator.Play(deathStateHash);
                break;
        }
    }
}
