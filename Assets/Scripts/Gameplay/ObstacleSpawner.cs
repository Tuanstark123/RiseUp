using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("--- Settings ---")]
    public GameObject[] obstaclePrefabs; // Chứa các loại chướng ngại vật ông muốn thả
    public float spawnRate = 1.5f;       // Cứ 1.5 giây thả 1 cục
    public float spawnHeightOffset = 10f;// Thả ở độ cao cách Camera 10 mét (ngoài mép trên màn hình)
    public float spawnWidth = 2.5f;      // Giới hạn thả theo chiều ngang (để không rớt tít ra ngoài viền)

    private float timer = 0f;

    void Update()
    {
        // --- ĐÃ SỬA: Chỉ ĐỨNG IM khi game "chưa bắt đầu" VÀ "chưa kết thúc" (tức là lúc mới mở app)
        if (GameManager.instance != null && !GameManager.instance.isGameStarted && !GameManager.instance.isGameOver) return;
        // Bộ đếm thời gian
        timer += Time.deltaTime;
        if (timer >= spawnRate)
        {
            SpawnObstacle();
            timer = 0f; // Reset đồng hồ
        }
    }

    void SpawnObstacle()
    {
        if (obstaclePrefabs.Length == 0) return;

        // 1. Chọn random 1 loại chướng ngại vật trong mảng
        GameObject prefab = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];

        // 2. Tính toán vị trí thả (X ngẫu nhiên, Y luôn cao hơn Camera)
        float randomX = Random.Range(-spawnWidth, spawnWidth);
        Vector3 spawnPos = new Vector3(randomX, transform.position.y + spawnHeightOffset, 0f);

        // 3. Đúc nó ra!
        Instantiate(prefab, spawnPos, Quaternion.identity);
    }
}
