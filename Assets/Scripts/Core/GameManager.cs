using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI; // Phải có cái này để dùng Image UI
using System.Collections;

public class GameManager : MonoBehaviour
{
    // Tạo một biến dùng chung (Singleton) để các Script khác dễ dàng gọi lệnh
    public static GameManager instance; 

    [Header("--- Game State ---")]
    public bool isGameStarted = false; // Trạng thái game (Chưa bắt đầu)
    public bool isGameOver = false; // --- THÊM BIẾN NÀY ĐỂ KHÓA GAME ---

    [Header("--- Player Objects ---")]
    public SpriteRenderer playerBalloon;   // Kéo GameObject PlayerBalloon vào đây
    public SpriteRenderer playerProtector; // Kéo GameObject PlayerProtector vào đây

    [Header("--- Skin Data (Copy từ Menu) ---")]
    public List<Sprite> balloonSkins;      // BỎ ĐÚNG 14 CÁI ẢNH BÓNG VÀO ĐÂY (Cùng thứ tự)
    public List<Sprite> protectorSkins;    // BỎ ĐÚNG 5 CÁI ẢNH KHIÊN VÀO ĐÂY (Cùng thứ tự)

    [Header("--- Effects ---")]
    public Image flashImage; // --- BIẾN MỚI CHO TIA CHỚP ---

    [Header("--- UI Panel ---")]
    public GameOverPanel gameOverPanelScript; // Kéo cái GameOverPanel vào đây

    void Awake()
    {
        // Gán quyền chỉ huy ngay khi vừa bật Game
        if (instance == null) instance = this;
    }

    void Start()
    {
        isGameStarted = false; // Đảm bảo mới vào là đứng im
        isGameOver = false; // Mới vào thì chưa Game Over

        // --- THÊM 2 DÒNG NÀY ĐỂ ĐẢM BẢO LÚC CHƠI LẠI NHÂN VẬT SẼ HIỆN RA ---
        if (playerBalloon != null) playerBalloon.gameObject.SetActive(true);
        if (playerProtector != null) playerProtector.gameObject.SetActive(true);

        LoadPlayerSkins();// Vừa vào scene là tải skin luôn

        // Đảm bảo tia chớp tàng hình lúc mới vào game
        if (flashImage != null)
        {
            Color c = flashImage.color;
            c.a = 0f;
            flashImage.color = c;
        }
    }

    void Update()
    {
        // ĐÃ SỬA: Chỉ cho phép bắt đầu nếu game CHƯA GAME OVER
        if (!isGameStarted && !isGameOver && Input.GetMouseButtonDown(0))
        {
            isGameStarted = true; 
            Debug.Log("GAME BẮT ĐẦU!");
        }

        // --- LOGIC HIỆU ỨNG: Dần dần làm mờ màn hình trắng ---
        if (flashImage != null && flashImage.color.a > 0)
        {
            Color c = flashImage.color;
            c.a -= Time.deltaTime * 3f; // Tốc độ mờ dần (3f là chớp rất nhanh)
            flashImage.color = c;
        }
    }

    // --- HÀM MỚI: GỌI KHI BÓNG NỔ ---
    public void TriggerGameOver()
    {
        isGameOver = true;      // Khóa vĩnh viễn không cho bấm chơi tiếp
        isGameStarted = false;  // Dừng mọi hoạt động

        // --- THÊM DÒNG NÀY ĐỂ GIẤU CÁI KHIÊN ĐI ---
        if (playerProtector != null)
        {
            playerProtector.gameObject.SetActive(false);
        }

        // --- KÍCH HOẠT FLASH KHI BÓNG NỔ ---
        if (flashImage != null)
        {
            Color c = flashImage.color;
            c.a = 0.8f; // Chớp sáng mạnh (nhưng không chói mù 100%)
            flashImage.color = c;
        }

        // --- CÚ CHỐT: RA LỆNH MỞ BẢNG ĐẾM NGƯỢC ---
        if (gameOverPanelScript != null)
        {
            // Cho flash sáng mờ đi khoảng 0.2 giây rồi mới hiện bảng
            StartCoroutine(OpenGameOverPanelRoutine());
        }
    }

    IEnumerator OpenGameOverPanelRoutine()
    {
        yield return new WaitForSeconds(0.2f); // Đợi chớp sáng mờ đi tí
        gameOverPanelScript.OpenPanel(); // Mở bảng đếm ngược
    }

    void LoadPlayerSkins()
    {
        // Đọc lại con số (Index) mà người chơi đã chọn bên Menu
        int savedBalloonIndex = PlayerPrefs.GetInt("SelectedBalloon", 0);
        int savedProtectorIndex = PlayerPrefs.GetInt("SelectedProtector", 0);

        // Đắp ảnh tương ứng lên nhân vật
        if (balloonSkins.Count > 0 && savedBalloonIndex < balloonSkins.Count)
        {
            playerBalloon.sprite = balloonSkins[savedBalloonIndex];
        }

        if (protectorSkins.Count > 0 && savedProtectorIndex < protectorSkins.Count)
        {
            playerProtector.sprite = protectorSkins[savedProtectorIndex];
        }
    }
}