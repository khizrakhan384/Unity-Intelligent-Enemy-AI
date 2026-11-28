
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class IndoorPlayerController : MonoBehaviour
{
    public float walkSpeed = 3f;
    public float runSpeed = 5.5f;
    public float gravity = -18f;
    public float turnSpeed = 12f;

    private CharacterController controller;
    private Animator animator;
    private float verticalVelocity;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 moveInput = new Vector3(h, 0f, v).normalized;

        bool running = Input.GetKey(KeyCode.LeftShift);
        float speed = running ? runSpeed : walkSpeed;

        if (moveInput.magnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveInput);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                turnSpeed * Time.deltaTime
            );
        }

        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 movement = moveInput * speed;
        movement.y = verticalVelocity;

        controller.Move(movement * Time.deltaTime);

        if (animator != null)
        {
            float animationSpeed = moveInput.magnitude *
                (running ? 1f : 0.5f);

            animator.SetFloat("Speed", animationSpeed);
        }
    }
}
