using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using KinematicCharacterController;
using KinematicCharacterController.Examples;


public class AnimationController : MonoBehaviour
{
    [Header("References")]
     public ExampleCharacterController characterController;
     public Animator animator;

    private void OnEnable()
    {
        if (characterController != null)
        {
            // 캐릭터 컨트롤러의 점프 이벤트를 구독
            characterController.OnJumped += PlayJumpAnimation;
            characterController.OnLandedEvent += HandleLanded;
        }
    }

    private void OnDisable()
    {
        if (characterController != null)
        {
            // 메모리 누수 방지를 위해 구독 해제
            characterController.OnJumped -= PlayJumpAnimation;
            characterController.OnLandedEvent -= HandleLanded;
        }
    }

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        Vector3 horizontalVelocity = characterController.Motor.Velocity;

        horizontalVelocity.y = 0f;

        animator.SetFloat("Speed", horizontalVelocity.magnitude / 10f);


        // 매 프레임마다 캐릭터가 땅에 잘 서 있는지 체크해서 애니메이터에 전달합니다.
        if (characterController != null && characterController.Motor != null && animator != null)
        {
            // KCC의 내장 기능인 IsStableOnGround를 활용해 땅 상태를 bool 값으로 보냅니다.
            bool isGrounded = characterController.Motor.GroundingStatus.IsStableOnGround;
            animator.SetBool("IsGrounded", isGrounded);
        }

    }

    private void PlayJumpAnimation()
    {
        if (animator != null)
        {
            animator.SetTrigger("Jump");
        }
    }
    private void HandleLanded()
    {
        if (animator != null)
        {
            animator.ResetTrigger("Jump");
        }
    }
}
