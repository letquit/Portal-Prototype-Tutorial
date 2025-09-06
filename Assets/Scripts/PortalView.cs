using System;
using System.Numerics;
using UnityEngine;
using Quaternion = UnityEngine.Quaternion;
using Vector3 = UnityEngine.Vector3;

/// <summary>
/// 传送门视图类，用于实现传送门的渲染效果
/// 通过在传送门另一端设置摄像机，将渲染结果显示在当前传送门上
/// </summary>
public class PortalView : MonoBehaviour
{
    public PortalView otherPortal;
    public Camera portalView;
    public Shader portalShader;
    
    [SerializeField] private MeshRenderer portalMesh;
    
    private Material portalMaterial;

    /// <summary>
    /// 初始化传送门视图组件
    /// 设置目标渲染纹理、材质和纹理映射关系
    /// </summary>
    private void Start()
    {
        otherPortal.portalView.targetTexture = new RenderTexture(Screen.width, Screen.height, 24);
        
        portalMaterial = new Material(portalShader);
        portalMaterial.mainTexture = otherPortal.portalView.targetTexture;
        portalMesh.material = portalMaterial;
    }

    /// <summary>
    /// 每帧更新传送门摄像机的位置、旋转和裁剪参数
    /// 实现从当前传送门看到另一端传送门视角的效果
    /// </summary>
    private void Update()
    {
        // 计算并设置传送门摄像机的位置
        Vector3 lookerPosition =
            otherPortal.transform.worldToLocalMatrix.MultiplyPoint3x4(Camera.main.transform.position);
        lookerPosition = new Vector3(-lookerPosition.x, lookerPosition.y, -lookerPosition.z);
        portalView.transform.localPosition = lookerPosition;
        
        // 计算并设置传送门摄像机的旋转
        Quaternion diffrence = transform.rotation * Quaternion.Inverse(otherPortal.transform.rotation * Quaternion.Euler(0, 180, 0));
        portalView.transform.rotation = diffrence * Camera.main.transform.rotation;
        
        // 设置近裁剪面距离以避免渲染冲突
        portalView.nearClipPlane = lookerPosition.magnitude;
    }
}

