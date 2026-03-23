using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("--- Target ---")]
    public Transform target; // Kéo PlayerBalloon vào đây

    private float offsetY;

    // --- BIẾN CHO HIỆU ỨNG TRÔI ---
    private bool isDrifting = false;
    private float driftSpeed = 0f;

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
        // KHI GAME OVER: Áp dụng hiệu ứng trôi chậm lại
        if (GameManager.instance != null && GameManager.instance.isGameOver)
        {
            if (!isDrifting)
            {
                isDrifting = true;
                driftSpeed = 4f; // Vận tốc trôi lên lúc bắt đầu nổ
            }

            // Phanh từ từ (Lerp giảm dần driftSpeed về 0)
            driftSpeed = Mathf.Lerp(driftSpeed, 0f, Time.deltaTime * 3f);
            
            // Đẩy Camera đi lên theo vận tốc trôi
            transform.position += Vector3.up * (driftSpeed * Time.deltaTime);

            return; // Dừng việc bám theo quả bóng
        }
        else
        {
            isDrifting = false; // Reset lại khi chơi mới
        }

        // KHI BÌNH THƯỜNG: Bám sát quả bóng
        if (target != null && target.gameObject.activeInHierarchy)
        {
            Vector3 newPos = transform.position;
            newPos.y = target.position.y + offsetY;
            transform.position = newPos;
        }
    }
}