using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("--- Target ---")]
    public Transform target; // Kéo PlayerBalloon vào đây

    private float offsetY;

    void Start()
    {
        if (target != null)
        {
            // Tính toán khoảng cách ban đầu giữa Camera và quả bóng
            offsetY = transform.position.y - target.position.y;
        }
    }

    void LateUpdate()
    {
        if (target != null)
        {
            // Cập nhật vị trí Camera: Trục X và Z đứng im, chỉ lấy trục Y của bóng + khoảng cách
            Vector3 newPos = transform.position;
            newPos.y = target.position.y + offsetY;
            transform.position = newPos;
        }
    }
}