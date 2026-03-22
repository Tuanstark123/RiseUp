using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    // Tạo một biến dùng chung (Singleton) để các Script khác dễ dàng gọi lệnh
    public static GameManager instance; 

    [Header("--- Game State ---")]
    public bool isGameStarted = false; // Trạng thái game (Chưa bắt đầu)

    [Header("--- Player Objects ---")]
    public SpriteRenderer playerBalloon;   // Kéo GameObject PlayerBalloon vào đây
    public SpriteRenderer playerProtector; // Kéo GameObject PlayerProtector vào đây

    [Header("--- Skin Data (Copy từ Menu) ---")]
    public List<Sprite> balloonSkins;      // BỎ ĐÚNG 14 CÁI ẢNH BÓNG VÀO ĐÂY (Cùng thứ tự)
    public List<Sprite> protectorSkins;    // BỎ ĐÚNG 5 CÁI ẢNH KHIÊN VÀO ĐÂY (Cùng thứ tự)

    void Awake()
    {
        // Gán quyền chỉ huy ngay khi vừa bật Game
        if (instance == null) instance = this;
    }

    void Start()
    {
        isGameStarted = false; // Đảm bảo mới vào là đứng im
        LoadPlayerSkins();// Vừa vào scene là tải skin luôn
    }

    void Update()
    {
        // CHỜ LỆNH: Nếu game chưa bắt đầu MÀ người chơi chạm vào màn hình
        if (!isGameStarted && Input.GetMouseButtonDown(0))
        {
            isGameStarted = true; // Phát lệnh BẮT ĐẦU!
            Debug.Log("GAME BẮT ĐẦU!");
        }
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