using System.Globalization;
using System.Runtime.InteropServices;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : NetworkBehaviour
{
    public float walkSpeed = 2f;
    public float runSpeed = 5f;
    public float jumpForce = 5f;
    public float gravity = -9.81f;

    private Vector2 movement;

    private CharacterController controller;
    private Animator animator;
    private Vector3 velocity;
    private bool isGrounded;
    private bool running = false;

    private InputAction sprintAction;
    public PlayerInput playerInput;

    private GameObject camera;


    void Awake()
    {
        controller = GetComponent<CharacterController>(); //Grabs the character controller
        animator = GetComponent<Animator>(); //Grabs the animator
        playerInput = GetComponent<PlayerInput>();
        camera = GetComponentInChildren<Camera>().gameObject;
    }

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            if (camera != null)
            {
                camera.SetActive(false);
            }
            if (playerInput != null)
            {
                playerInput.enabled = false;
            }
            return;
        }


        if (camera != null)
        {
            camera.SetActive(true);
        }

        sprintAction = GetComponent<PlayerInput>().actions["Sprint"];
    }

    void Update()
    {
        if (!IsOwner || !IsSpawned) return;

        isGrounded = controller.isGrounded; //Checks if the player is grounded using the character controller
        running = sprintAction.IsPressed(); //Checks if the player is running

        if (isGrounded && animator.GetBool("IsJumping") && velocity.y < 0)//See if the player lands back down on the ground
        {
            velocity.y = -2f;
            animator.SetBool("IsJumping", false);
        }

        Vector3 move = transform.right * movement.x + transform.forward * movement.y; //Sees if the player is moving or not
        float speed = running ? runSpeed : walkSpeed; //Sets the players speed
        controller.Move(move * speed * Time.deltaTime); //Moves the player in using the character controller

        // Set Animator parameters
        animator.SetFloat("Speed", move.magnitude * speed); 

        //// Jumping
        //if (Input.GetButtonDown("Jump") && isGrounded)
        //{
        //    velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
        //    animator.SetBool("IsJumping", true);
        //}

        velocity.y += gravity * Time.deltaTime; //gravity 
        controller.Move(velocity * Time.deltaTime); 
    }

    //Implementing the new input system
    void OnJump() //On Space the player jumps
    {
        if (!IsOwner) return;

        if (isGrounded) //Checks if the player is on the ground
        {
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);

            animator.SetBool("IsJumping", true);
        }
    }

    void OnMove(InputValue value) //Sees if any of the inputs will move the player
    {
        if (!IsOwner) return;

        movement = value.Get<Vector2>();
    }
}