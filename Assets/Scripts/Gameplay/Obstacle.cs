using UnityEngine;
using System.Collections; // Cần dòng này để chạy Coroutine (Hiệu ứng theo thời gian)

public class Obstacle : MonoBehaviour
{
    private Camera mainCam;
    private bool isFading = false;

    void Start()
    {
        mainCam = Camera.main;
    }

    void Update()
    {
        // Rớt khỏi màn hình -> Tự hủy ngay cho đỡ lag
        if (transform.position.y < mainCam.transform.position.y - 15f && !isFading)
        {
            Destroy(gameObject);
        }
    }

    // --- HÀM MỚI: KIỂM TRA CHẠM VÀO MÂY ---
    void OnTriggerEnter2D(Collider2D col)
    {
        // Nếu cục gạch bị hất chạm vào vùng Trigger của đám mây
        if (col.CompareTag("CloudZone"))
        {
            FadeAndDestroy(); // Kích hoạt tàng hình ngay lập tức!
        }
    }

    public void FadeAndDestroy()
    {
        if (!isFading)
        {
            isFading = true;
            
            // Tắt va chạm ngay lập tức để gạch đang tàng hình không vô tình làm nổ bóng
            Collider2D col = GetComponent<Collider2D>();
            if (col != null) col.enabled = false;

            // Chạy hiệu ứng mờ dần
            StartCoroutine(FadeRoutine());
        }
    }

    IEnumerator FadeRoutine()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            Color c = sr.color;
            // Trừ dần thanh Alpha (A) cho đến khi vô hình
            while (c.a > 0f)
            {
                c.a -= Time.deltaTime * 5f; // Tốc độ mờ (5f là khá nhanh và mượt)
                sr.color = c;
                yield return null; 
            }
        }
        
        // Mờ hẳn rồi thì xóa sổ hoàn toàn khỏi màn hình
        Destroy(gameObject);
    }
}