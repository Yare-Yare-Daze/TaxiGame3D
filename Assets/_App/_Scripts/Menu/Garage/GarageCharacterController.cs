using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GarageCharacterController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float lookSpeed = 2f;
    [SerializeField] private float minLookX = -80f;
    [SerializeField] private float maxLookX = 80f;
    
    private CharacterController _characterController;
    private Camera _camera;
    private Transform _cameraSocket;

    private float mouseX;
    private float mouseY;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
        _camera = Camera.main;
        _cameraSocket = transform.GetChild(0);

        // Ensure the camera starts at the correct position and orientation
        _camera.transform.position = _cameraSocket.position;
        _camera.transform.rotation = _cameraSocket.rotation;
    }

    private void Update()
    {
        Move();
        Look();
    }

    private void Move()
    {
        float inputX = Input.GetAxis("Horizontal");
        float inputZ = Input.GetAxis("Vertical");

        Vector3 moveDirection = new Vector3(inputX, 0, inputZ);
        moveDirection = _camera.transform.TransformDirection(moveDirection);
        moveDirection.y = 0; // Prevent vertical movement

        _characterController.Move(moveDirection * moveSpeed * Time.deltaTime);
    }

    private void Look()
    {
        mouseX += Input.GetAxis("Mouse X") * lookSpeed;
        mouseY -= Input.GetAxis("Mouse Y") * lookSpeed; // Inverted Y for natural look
        mouseY = Mathf.Clamp(mouseY, minLookX, maxLookX);

        // Rotate the camera around the Y axis
        transform.rotation = Quaternion.Euler(0, mouseX, 0);

        // Rotate the camera around the X axis
        _camera.transform.localRotation = Quaternion.Euler(mouseY, mouseX, 0);

        // Update the camera position to the socket position
        _camera.transform.position = _cameraSocket.position;
    }
}
