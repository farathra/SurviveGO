using System.Runtime.CompilerServices;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    private CharacterController controller;

    [Header("Movement Settings")]
    [SerializeField] private float speed = 12f;
    [SerializeField] private float gravity = -30f;
    [SerializeField] private float jumpHeight = 2f;
    private float xInput;
    private float zInput;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundDistance = 0.4f;
    [SerializeField] private LayerMask groundLayer;

    private Vector3 velocity;

    [SerializeField] private bool isGrounded;


    private void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        HandleCollision();
        HandleInput();
        HandleMovement();
    }


    private void HandleInput()
    {
        xInput = Input.GetAxis("Horizontal");
        zInput = Input.GetAxis("Vertical");

        if (Input.GetButton("Jump") && isGrounded)
        {
            Jump();
        }
    }

    private void HandleMovement()
    {
        Vector3 move = transform.right * xInput + transform.forward * zInput;
        controller.Move(move * speed * Time.deltaTime);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    private void HandleCollision()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundLayer);
    }

    private void Jump()
    {
        velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawSphere(groundCheck.position, groundDistance);
    }
}