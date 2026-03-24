using UnityEngine;
using TMPro;

public class LevelManager : MonoBehaviour
{
    [Header("--- References ---")]
    public GameObject levelBlockPrefab; 
    public Transform player;            
    public TextMeshProUGUI levelUIText; // Vẫn kéo cái LevelCount vào đây nhé

    [Header("--- Settings ---")]
    public float blockHeight = 40f;     
    public int totalLevels = 45;        
    public Color[] backgroundColors;    
    
    // --- THÊM BIẾN NÀY ĐỂ RÚT NGẮN KHOẢNG CÁCH MÀN 1 ---
    public float firstCloudDistance = 15f; // Khoảng cách từ điểm xuất phát tới mây màn 1

    private float spawnY;               
    private int currentLevelToSpawn = 1;
    private int activeLevel = 0;        

    void Start()
    {
        // Màn đầu tiên sẽ xuất hiện gần hơn
        spawnY = firstCloudDistance; 

        SpawnLevelBlock();
        SpawnLevelBlock();
    }

    void Update()
    {
        if (player != null && player.position.y > spawnY - (blockHeight * 2))
        {
            SpawnLevelBlock();
        }

        if (player != null && GameManager.instance != null && GameManager.instance.isGameStarted)
        {
            // Tính toán level hiện tại
            int newActiveLevel = 0;
            if (player.position.y >= firstCloudDistance)
            {
                // Vượt qua mây đầu tiên mới tính là qua màn mới
                newActiveLevel = Mathf.FloorToInt((player.position.y - firstCloudDistance) / blockHeight) + 1;
            }

            if (newActiveLevel != activeLevel && newActiveLevel <= totalLevels)
            {
                activeLevel = newActiveLevel;
                if (levelUIText != null)
                {
                    // ĐÃ SỬA: Chỉ in ra đúng con số, không kèm chữ "/ 45 LEVEL" nữa
                    levelUIText.text = activeLevel.ToString();
                }

                // --- ĐÃ SỬA: Gọi hiệu ứng Fade thay vì Destroy ngay lập tức ---
                GameObject[] oldObstacles = GameObject.FindGameObjectsWithTag("Obstacle");
                foreach (GameObject obs in oldObstacles)
                {
                    Obstacle obsScript = obs.GetComponent<Obstacle>();
                    if (obsScript != null) 
                        obsScript.FadeAndDestroy(); // Chạy hiệu ứng mờ
                    else 
                        Destroy(obs); // Đề phòng lỗi
                }
            }
        }
    }

    void SpawnLevelBlock()
    {
        if (currentLevelToSpawn > totalLevels) return;

        GameObject block = Instantiate(levelBlockPrefab, new Vector3(0, spawnY, 0), Quaternion.identity);
        
        Transform bg = block.transform.Find("Background");
        if (bg != null && backgroundColors.Length > 0)
        {
            Color randomColor = backgroundColors[Random.Range(0, backgroundColors.Length)];
            bg.GetComponent<SpriteRenderer>().color = randomColor;
        }

        Transform levelTextObj = block.transform.Find("LevelText");
        if (levelTextObj != null)
        {
            levelTextObj.GetComponent<TextMeshPro>().text = currentLevelToSpawn.ToString();
        }

        spawnY += blockHeight;
        currentLevelToSpawn++;
    }
}