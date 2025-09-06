using System.Collections;
using UnityEngine;

/// <summary>
/// 玩家控制器类，用于控制角色的移动、跳跃和视角旋转。
/// </summary>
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

    /// <summary>
    /// Unity生命周期函数，在对象启用时调用一次。
    /// 初始化角色控制器、相机引用，并锁定鼠标指针。
    /// </summary>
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

    /// <summary>
    /// Unity生命周期函数，每帧调用一次。
    /// 处理玩家输入，包括视角控制、角色移动和跳跃逻辑。
    /// </summary>
    private void Update()
    {
        // 根据鼠标X轴输入旋转角色。
        transform.Rotate(0, Input.GetAxis("Mouse X") * sensitivity, 0);
        // 根据鼠标Y轴输入旋转相机。
        playerCamera.Rotate(-Input.GetAxis("Mouse Y") * sensitivity, 0, 0);

        // 检查相机局部旋转Y轴是否非零，防止万向锁问题
        if (playerCamera.localRotation.eulerAngles.y != 0)
        {
            // 如果相机的局部旋转在Y轴上不为零，则根据鼠标Y轴输入旋转相机。
            playerCamera.Rotate(Input.GetAxis("Mouse Y") * sensitivity, 0, 0);
        }
        
        // 计算水平和垂直方向上的移动向量
        moveDirection = new Vector3(Input.GetAxis("Horizontal") * moveSpeed, moveDirection.y, Input.GetAxis("Vertical") * moveSpeed);
        // 将移动方向从本地坐标系转换为世界坐标系
        moveDirection = transform.TransformDirection(moveDirection);

        // 判断角色是否着地
        if (controller.isGrounded)
        {
            // 检查是否按下跳跃键
            if (Input.GetButton("Jump"))
            {
                moveDirection.y = jumpForce;
            }
            else
            {
                moveDirection.y = 0;
            }
        }
        
        // 应用重力影响
        moveDirection.y -= gravity * Time.deltaTime;
        // 执行移动操作
        controller.Move(moveDirection * Time.deltaTime);
    }

    /// <summary>
    /// 暂停控制器功能，通过协程短暂禁用并重新启用CharacterController组件。
    /// </summary>
    public void PauseController() => StartCoroutine(PauseControllerCoroutine());
    
    /// <summary>
    /// 协程：暂停控制器功能。
    /// 禁用CharacterController一段时间后重新启用，用于处理某些碰撞或状态切换问题。
    /// </summary>
    /// <returns>IEnumerator接口，支持协程执行。</returns>
    private IEnumerator PauseControllerCoroutine()
    {
        controller.enabled = false;
        yield return new WaitForSeconds(0.05f);
        controller.enabled = true;
    }
}
