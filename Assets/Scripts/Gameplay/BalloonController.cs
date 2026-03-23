using UnityEngine;

public class BalloonController : MonoBehaviour
{
    [Header("--- Settings ---")]
    public float moveSpeed = 2f; // Tốc độ bay lên của quả bóng
    public GameObject explosionPrefab; // KÉO CÁI PREFAB EXPLOSIONEFFECT VÀO ĐÂY    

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

    // --- HÀM XỬ LÝ KHI BỊ CHƯỚNG NGẠI VẬT TÔNG TRÚNG ---
    void OnTriggerEnter2D(Collider2D col)
    {
        // Khi chướng ngại vật đi lướt vào vùng Trigger của quả bóng
        if (col.CompareTag("Obstacle"))
        {
            if (explosionPrefab != null)
            {
                Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            }

            // --- ĐÃ SỬA: Gọi hàm TriggerGameOver thay vì tự chỉnh biến ---
            if (GameManager.instance != null)
            {
                GameManager.instance.TriggerGameOver(); 
                Debug.Log("GAME OVER!!!");
            }

            gameObject.SetActive(false);
        }
    }
}