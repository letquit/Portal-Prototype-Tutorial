using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement details")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float gravity = 15f;
    
    private Vector3 moveDirection;
    
    [Header("Camera details")]
    [SerializeField] public float sensitivity = 1f;
    
    private Transform playerCamera;
    private CharacterController controller;

    // Unity消息 | 0引用
    private void Start()
    {
        // 获取CharacterController组件。
        controller = GetComponent<CharacterController>();
        // 获取子对象中的Camera组件并获取其Transform。
        playerCamera = GetComponentInChildren<Camera>().transform;

        // 锁定鼠标指针状态。
        Cursor.lockState = CursorLockMode.Locked;
        // 隐藏鼠标指针。
        Cursor.visible = false;
    }

    // Unity消息 | 0引用
    private void Update()
    {
        // 根据鼠标X轴输入旋转角色。
        transform.Rotate(0, Input.GetAxis("Mouse X") * sensitivity, 0);
        // 根据鼠标Y轴输入旋转相机。
        playerCamera.Rotate(-Input.GetAxis("Mouse Y") * sensitivity, 0, 0);

        if (playerCamera.localRotation.eulerAngles.y != 0)
        {
            // 如果相机的局部旋转在Y轴上不为零，则根据鼠标Y轴输入旋转相机。
            playerCamera.Rotate(Input.GetAxis("Mouse Y") * sensitivity, 0, 0);
        }
        
        moveDirection = new Vector3(Input.GetAxis("Horizontal") * moveSpeed, moveDirection.y, Input.GetAxis("Vertical") * moveSpeed);
        moveDirection = transform.TransformDirection(moveDirection);

        if (controller.isGrounded)
        {
            if (Input.GetButton("Jump"))
            {
                moveDirection.y = jumpForce;
            }
            else
            {
                moveDirection.y = 0;
            }
        }
        
        moveDirection.y -= gravity * Time.deltaTime;
        controller.Move(moveDirection * Time.deltaTime);
    }

    public void PauseController() => StartCoroutine(PauseControllerCoroutine());
    
    private IEnumerator PauseControllerCoroutine()
    {
        controller.enabled = false;
        yield return new WaitForSeconds(0.05f);
        controller.enabled = true;
    }
}
