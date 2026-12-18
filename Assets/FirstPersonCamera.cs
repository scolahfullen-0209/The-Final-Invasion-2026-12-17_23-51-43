using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonCamera : MonoBehaviour
{
    public Transform cameraHolder;
    public float mouseSensitivity = 100f;
    private float xRot, yRot;

    public float moveSpeed = 5f;
    private CharacterController controller;

    public float gravity = -9.81f;
    private float verticalVelocity;
    public float jumpHeight = 1.5f;

    // Start is called before the first frame update
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        // mouse inputs for camera
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        // rotate entire character on Y axis
        yRot = mouseX * mouseSensitivity * Time.deltaTime;
        transform.Rotate(0f, yRot, 0f);

        // rotate only camera on X axis
        xRot -= mouseY * mouseSensitivity * Time.deltaTime;
        xRot = Mathf.Clamp(xRot, -90f, 90f);
        cameraHolder.localRotation = Quaternion.Euler(xRot, 0, 0);

        // unlock & show mouse when hitting escape (use this in conjunction with a pause menu)
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        // movement input
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        // get a normalized movement vector
        Vector3 moveDir = moveX * transform.right + moveY * transform.forward;
        moveDir = moveDir.normalized;

        //controller.Move(moveDir * moveSpeed * Time.deltaTime);

        // apply jump force calculation to reach a specified jump height
        if (controller.isGrounded && Input.GetButtonDown("Jump"))
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // keep the character grounded without exponentially increasing downwards velocity
        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }

        // apply gravity
        verticalVelocity += gravity * Time.deltaTime;

        // apply vertical velocity to end velocity
        Vector3 velocity = moveDir * moveSpeed;
        velocity.y = verticalVelocity;
        // move character
        controller.Move(velocity * Time.deltaTime);
    }
}