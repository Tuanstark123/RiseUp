using UnityEngine;

public class BalloonController : MonoBehaviour
{
    [Header("--- Settings ---")]
    public float moveSpeed = 2f; // Tốc độ bay lên của quả bóng

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        // KẾT NỐI VỚI CHỈ HUY: Nếu game CHƯA bắt đầu -> Đứng im và không làm gì cả
        if (GameManager.instance != null && !GameManager.instance.isGameStarted)
        {
            rb.velocity = Vector2.zero; 
            return; // Lệnh return sẽ chặn không cho code bên dưới chạy
        }

        // Game đã bắt đầu -> Bay thẳng lên trên
        rb.velocity = new Vector2(0f, moveSpeed);
    }
}