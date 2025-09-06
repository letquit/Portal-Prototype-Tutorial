using UnityEngine;

/// <summary>
/// 传送门传送器类，用于实现两个传送门之间的物体传送功能
/// </summary>
public class PortalTeleporter : MonoBehaviour
{
    /// <summary>
    /// 关联的另一个传送门传送器实例
    /// </summary>
    public PortalTeleporter otherTeleport;

    /// <summary>
    /// 当碰撞体持续触发时调用此方法，用于检测是否需要进行传送
    /// </summary>
    /// <param name="other">触发传送的碰撞体对象</param>
    private void OnTriggerStay(Collider other)
    {
        // 计算物体相对于传送门的局部Z坐标位置
        float zPosition = transform.worldToLocalMatrix.MultiplyPoint3x4(other.transform.position).z;
        
        // 当物体位于传送门背面时执行传送逻辑
        if (zPosition < 0)
            Teleport(other.transform);
    }

    /// <summary>
    /// 执行传送逻辑，将指定物体传送到关联的另一个传送门
    /// </summary>
    /// <param name="objectToTeleport">需要传送的物体变换组件</param>
    private void Teleport(Transform objectToTeleport)
    {
        // 暂停玩家控制器（如果是玩家对象）
        objectToTeleport.GetComponent<PlayerController>()?.PauseController();
        
        // 计算物体在当前传送门坐标系中的位置，并进行坐标转换
        Vector3 localPosition = transform.worldToLocalMatrix.MultiplyPoint3x4(objectToTeleport.position);
        // 镜像翻转X和Z坐标以实现正确的传送位置映射
        localPosition  =new Vector3(-localPosition.x, localPosition.y, -localPosition.z);
        // 将局部坐标转换为世界坐标并应用到物体上
        objectToTeleport.position = otherTeleport.transform.localToWorldMatrix.MultiplyPoint3x4(localPosition);
        
        // 计算旋转差值，确保物体传送后朝向正确
        Quaternion diffrence = otherTeleport.transform.rotation * Quaternion.Inverse(transform.rotation * Quaternion.Euler(0, 180, 0));
        // 应用旋转变换
        objectToTeleport.rotation = diffrence * objectToTeleport.rotation;
    }
}
