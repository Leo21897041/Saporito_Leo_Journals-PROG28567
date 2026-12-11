using UnityEngine;

public class PlayerVisualsPROF : MonoBehaviour
{
    public Animator animator;
    public SpriteRenderer bodyRenderer;
    public PlayerControllerPROF playerController;

    /*    private readonly int isWalkingHash = Animator.StringToHash("IsWalking");
        private readonly int isGroundedHash = Animator.StringToHash("IsGrounded");
        private readonly int dieParamHash = Animator.StringToHash("Die");*/

    private readonly int idleStateHash = Animator.StringToHash("Idle");
    private readonly int walkingStateHash = Animator.StringToHash("Walking");
    private readonly int jumpingStateHash = Animator.StringToHash("Jumping");
    private readonly int deathStateHash = Animator.StringToHash("Death");
    private readonly int downAttackStateHash = Animator.StringToHash("Down Attack");
    private readonly int sideAttackStateHash = Animator.StringToHash("Side Attack");

    private void OnEnable()
    {
        playerController.OnStateChanged += UpdateAnimatorState;
    }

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
            case PlayerControllerPROF.FacingDirection.left:
                bodyRenderer.flipX = true;
                break;
            case PlayerControllerPROF.FacingDirection.right:
                bodyRenderer.flipX = false;
                break;
        }
    }

    private void UpdateAnimatorState()
    {
        switch (playerController.CurrentState)
        {
            case PlayerControllerPROF.CharacterState.idle:
                animator.Play(idleStateHash);
                break;
            case PlayerControllerPROF.CharacterState.walking:
                animator.Play(walkingStateHash);
                break;
            case PlayerControllerPROF.CharacterState.jumping:
                animator.Play(jumpingStateHash);
                break;
            case PlayerControllerPROF.CharacterState.dead:
                animator.Play(deathStateHash);
                break;
            case PlayerControllerPROF.CharacterState.downAttack:
                animator.Play(downAttackStateHash);
                break;
            case PlayerControllerPROF.CharacterState.sideAttack:
                animator.Play(sideAttackStateHash);
                break;
        }
    }

    private void OnDisable()
    {
        playerController.OnStateChanged -= UpdateAnimatorState;
    }
}
