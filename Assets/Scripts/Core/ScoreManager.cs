using UnityEngine;
using TMPro; // Đừng quên thư viện này để dùng TextMeshPro

public class ScoreManager : MonoBehaviour
{
    [Header("--- References ---")]
    public Transform playerBalloon;     // Kéo PlayerBalloon vào đây
    public TextMeshProUGUI scoreText;   // Kéo cái ScoreCount vào đây

    [Header("--- Settings ---")]
    public float scoreMultiplier = 1f;  // Hệ số nhân điểm (Tăng lên nếu muốn điểm nhảy nhanh hơn)

    private float startY;
    private int currentScore = 0;

    void Start()
    {
        // Ghi nhớ vị trí xuất phát của quả bóng
        if (playerBalloon != null)
        {
            startY = playerBalloon.position.y;
        }
    }

    void Update()
    {
        // Chỉ tính điểm khi game đã bắt đầu và quả bóng vẫn còn sống (chưa bị tắt Active)
        if (GameManager.instance != null && GameManager.instance.isGameStarted && playerBalloon.gameObject.activeInHierarchy)
        {
            // Tính toán quãng đường đã bay được
            float distance = playerBalloon.position.y - startY;

            // Nếu bóng bay lên (khoảng cách > 0) thì mới cộng điểm
            if (distance > 0)
            {
                // Làm tròn số xuống và nhân với hệ số
                int newScore = Mathf.FloorToInt(distance * scoreMultiplier);

                // Chỉ cập nhật UI khi điểm số thực sự thay đổi (để tối ưu hiệu suất)
                if (newScore > currentScore)
                {
                    currentScore = newScore;
                    if (scoreText != null)
                    {
                        scoreText.text = currentScore.ToString();
                    }
                }
            }
        }
    }
}