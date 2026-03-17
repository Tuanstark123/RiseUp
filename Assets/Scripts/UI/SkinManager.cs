using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class SkinManager : MonoBehaviour
{
    [Header("--- UI Elements ---")]
    public Image balloonTabBtn;
    public Image protectorTabBtn;
    public Sprite tabSelectedSprite;
    public Sprite tabUnselectedSprite;

    [Header("--- Preview & Player ---")]
    public SpriteRenderer playerBalloon;   // Kéo SpriteRenderer của quả bóng vào
    public SpriteRenderer playerProtector; // Kéo SpriteRenderer của cái khiên vào
    public Image previewImage;             // Ảnh xem trước trong Panel

    [Header("--- Data ---")]
    public List<Sprite> balloonSkins;
    public List<Sprite> protectorSkins;

    private bool isBalloonTab = true;
    private int selectedBalloonIndex;
    private int selectedProtectorIndex;

    void Start()
    {
        // Load lại skin đã lưu
        selectedBalloonIndex = PlayerPrefs.GetInt("SelectedBalloon", 0);
        selectedProtectorIndex = PlayerPrefs.GetInt("SelectedProtector", 0);

        ApplySkins();
        SwitchTab(true); // Mặc định mở tab Balloon
    }

    // 1. Hàm đổi Tab
    public void SwitchTab(bool isBalloon)
    {
        isBalloonTab = isBalloon;

        // Đổi Sprite cho nút Tab
        balloonTabBtn.sprite = isBalloon ? tabSelectedSprite : tabUnselectedSprite;
        protectorTabBtn.sprite = isBalloon ? tabUnselectedSprite : tabSelectedSprite;

        // Cập nhật lại danh sách hiển thị (Bạn có thể làm thêm logic sinh ra các ô skin ở đây)
        UpdatePreview();
    }

    // 2. Hàm chọn một Skin cụ thể (Gán vào các ô skin trong ScrollView)
    public void SelectSkin(int index)
    {
        if (isBalloonTab) selectedBalloonIndex = index;
        else selectedProtectorIndex = index;

        UpdatePreview();
    }

    void UpdatePreview()
    {
        if (isBalloonTab) previewImage.sprite = balloonSkins[selectedBalloonIndex];
        else previewImage.sprite = protectorSkins[selectedProtectorIndex];
    }

    // 3. Hàm Save và Thoát (Gán vào nút Selected)
    public void SaveAndClose()
    {
        PlayerPrefs.SetInt("SelectedBalloon", selectedBalloonIndex);
        PlayerPrefs.SetInt("SelectedProtector", selectedProtectorIndex);
        PlayerPrefs.Save();

        ApplySkins(); // Cập nhật trực tiếp lên nhân vật trong game
        gameObject.SetActive(false); // Đóng panel
    }

    void ApplySkins()
    {
        if (playerBalloon != null) playerBalloon.sprite = balloonSkins[selectedBalloonIndex];
        if (playerProtector != null) playerProtector.sprite = protectorSkins[selectedProtectorIndex];
    }
}