using UnityEngine;

public class ProtectorController : MonoBehaviour
{
    private Rigidbody2D rb;
    private Camera mainCam;
    
    private Vector3 lastMousePos;
    private bool isDragging = false;

    [Header("--- Settings ---")]
    [Tooltip("Tốc độ này phải bằng đúng tốc độ của quả bóng")]
    public float upSpeed = 2f; 
    
    [Tooltip("Khoảng cách giữ lại ở viền (Tăng lên nếu khiên bị lẹm ra ngoài)")]
    public float clampPadding = 0.5f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        mainCam = Camera.main;
    }

    void Update()
    {
        // KẾT NỐI VỚI CHỈ HUY: Game chưa bắt đầu thì không cho vuốt
        if (GameManager.instance != null && !GameManager.instance.isGameStarted) return;

        if (Input.GetMouseButtonDown(0))
        {
            isDragging = true;
            lastMousePos = Input.mousePosition;
        }
        else if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }
    }

    void FixedUpdate()
    {
        // KẾT NỐI VỚI CHỈ HUY: Game chưa bắt đầu thì không trôi lên
        if (GameManager.instance != null && !GameManager.instance.isGameStarted) return;
        
        Vector2 targetPos = rb.position;

        // 1. Quán tính bay lên cùng Camera
        targetPos.y += upSpeed * Time.fixedDeltaTime;

        // 2. Tính toán di chuyển theo ngón tay
        if (isDragging)
        {
            Vector3 currentMousePos = Input.mousePosition;
            Vector3 screenDelta = currentMousePos - lastMousePos;

            float screenToWorldRatio = (mainCam.orthographicSize * 2f) / Screen.height;
            Vector2 worldDelta = new Vector2(screenDelta.x, screenDelta.y) * screenToWorldRatio;

            targetPos += worldDelta;
            lastMousePos = currentMousePos;
        }

        // --- CẬP NHẬT MỚI: GIỚI HẠN RANH GIỚI (CLAMPING) ---
        // Tính toán 4 bức tường vô hình dựa trên kích thước Camera hiện tại
        float camHalfHeight = mainCam.orthographicSize;
        float camHalfWidth = camHalfHeight * mainCam.aspect;

        float minX = mainCam.transform.position.x - camHalfWidth + clampPadding;
        float maxX = mainCam.transform.position.x + camHalfWidth - clampPadding;
        float minY = mainCam.transform.position.y - camHalfHeight + clampPadding;
        float maxY = mainCam.transform.position.y + camHalfHeight - clampPadding;

        // Ép tọa độ của cái khiên không được vượt qua 4 bức tường này
        targetPos.x = Mathf.Clamp(targetPos.x, minX, maxX);
        targetPos.y = Mathf.Clamp(targetPos.y, minY, maxY);

        // Áp dụng vị trí cuối cùng
        rb.MovePosition(targetPos);
    }
}