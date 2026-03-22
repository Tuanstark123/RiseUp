using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro; 

public class SkinManager : MonoBehaviour
{
    [Header("--- UI Elements ---")]
    public Image balloonTabBtn;
    public Image protectorTabBtn;
    public Sprite tabSelectedSprite;
    public Sprite tabUnselectedSprite;
    
    public Transform balloonGrid; 
    public Transform protectorGrid;

    [Header("--- Prefabs ---")]
    public GameObject skinCellPrefab; 

    [Header("--- Preview & Player ---")]
    public SpriteRenderer playerBalloon;   
    public SpriteRenderer playerProtector; 
    public Image previewImage;

    // --- THÊM PHẦN NÀY ---
    [Header("--- Main Menu Visuals ---")]
    public Image mainMenuBalloon;     // Ảnh quả bóng ngoài màn hình chính
    public Image mainMenuProtector;   // Ảnh cái khiên ngoài màn hình chính (nếu có)             

    [Header("--- Indicator Styles (MỚI) ---")]
    public Image indicatorBg;           // Nơi nhận Image nền của dòng thông báo
    public Sprite bgSelectedSprite;     // Hình nền lúc được trang bị (Sáng)
    public Sprite bgSelectSprite;       // Hình nền lúc xem trước (Mờ)
    public Color textSelectedColor = Color.white; // Chữ rõ (Alpha = 1)
    public Color textSelectColor = new Color(1f, 1f, 1f, 0.5f); // Chữ mờ (Alpha = 0.5)

    [Header("--- Texts ---")]
    public TextMeshProUGUI conditionText; 
    public TextMeshProUGUI selectBtnText; 

    [Header("--- Data ---")]
    public List<Sprite> balloonSkins;
    public List<string> balloonConditions; 
    
    public List<Sprite> protectorSkins;
    public List<string> protectorConditions; 

    private bool isBalloonTab = true;
    private int selectedBalloonIndex;
    private int selectedProtectorIndex;
    private int currentViewIndex = 0;

    void Start()
    {
        selectedBalloonIndex = PlayerPrefs.GetInt("SelectedBalloon", 0);
        selectedProtectorIndex = PlayerPrefs.GetInt("SelectedProtector", 0);

        InitializeGrid(balloonGrid, balloonSkins, balloonConditions, true);
        InitializeGrid(protectorGrid, protectorSkins, protectorConditions, false);

        ApplySkins();
        SwitchTab(true); 
    }

    void InitializeGrid(Transform gridParent, List<Sprite> skins, List<string> conditions, bool isBalloon)
    {
        foreach (Transform child in gridParent)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < skins.Count; i++)
        {
            GameObject newCell = Instantiate(skinCellPrefab, gridParent);
            
            Transform skinObj = newCell.transform.Find("Skin");
            if (skinObj != null)
            {
                skinObj.GetComponent<Image>().sprite = skins[i]; 
            }

            Transform lockIcon = newCell.transform.Find("LockIcon");
            if (lockIcon != null)
            {
                bool isUnlocked = string.IsNullOrEmpty(conditions[i]);
                lockIcon.gameObject.SetActive(!isUnlocked); 
            }

            int index = i; 
            newCell.GetComponent<Button>().onClick.AddListener(() => SelectSkin(index));
        }
    }

    public void SwitchTab(bool isBalloon)
    {
        isBalloonTab = isBalloon;
        balloonTabBtn.sprite = isBalloon ? tabSelectedSprite : tabUnselectedSprite;
        protectorTabBtn.sprite = isBalloon ? tabUnselectedSprite : tabSelectedSprite;

        if (balloonGrid != null) balloonGrid.gameObject.SetActive(isBalloon);
        if (protectorGrid != null) protectorGrid.gameObject.SetActive(!isBalloon);

        currentViewIndex = isBalloonTab ? selectedBalloonIndex : selectedProtectorIndex;
        UpdatePreview();
    }

    // Hàm này sẽ ép giao diện quay về đúng skin đang mặc
    public void ResetView()
    {
        // 1. Cập nhật lại chỉ số an toàn từ bộ nhớ
        selectedBalloonIndex = PlayerPrefs.GetInt("SelectedBalloon", 0);
        selectedProtectorIndex = PlayerPrefs.GetInt("SelectedProtector", 0);

        // 2. Ép vị trí xem trước quay trở về đúng skin đang được trang bị
        currentViewIndex = isBalloonTab ? selectedBalloonIndex : selectedProtectorIndex;
        
        // 3. Cập nhật lại hình ảnh và chữ trên màn hình ngay lập tức
        UpdatePreview(); 
    }

    public void SelectSkin(int index)
    {
        currentViewIndex = index; 
        
        string condition = isBalloonTab ? balloonConditions[index] : protectorConditions[index];
        bool isUnlocked = string.IsNullOrEmpty(condition);

        if (isUnlocked)
        {
            if (isBalloonTab) selectedBalloonIndex = index;
            else selectedProtectorIndex = index;

            PlayerPrefs.SetInt("SelectedBalloon", selectedBalloonIndex);
            PlayerPrefs.SetInt("SelectedProtector", selectedProtectorIndex);
            PlayerPrefs.Save();
            ApplySkins(); 
        }
        UpdatePreview(); 
    }

    void UpdatePreview()
    {
        previewImage.sprite = isBalloonTab ? balloonSkins[currentViewIndex] : protectorSkins[currentViewIndex];

        string condition = isBalloonTab ? balloonConditions[currentViewIndex] : protectorConditions[currentViewIndex];
        bool isUnlocked = string.IsNullOrEmpty(condition);

        if (isUnlocked)
        {
            conditionText.text = ""; 
            int currentEquipped = isBalloonTab ? selectedBalloonIndex : selectedProtectorIndex;
            
            if (currentViewIndex == currentEquipped)
            {
                // TRẠNG THÁI: ĐANG TRANG BỊ
                selectBtnText.text = "SELECTED";
                selectBtnText.color = textSelectedColor;
                if (indicatorBg != null) indicatorBg.sprite = bgSelectedSprite;
            }
            else 
            {
                // TRẠNG THÁI: XEM TRƯỚC (Nhưng đã mở khóa)
                selectBtnText.text = "SELECT"; 
                selectBtnText.color = textSelectColor;
                if (indicatorBg != null) indicatorBg.sprite = bgSelectSprite;
            }
        }
        else
        {
            // TRẠNG THÁI: BỊ KHÓA
            conditionText.text = condition; 
            selectBtnText.text = "SELECT";  
            selectBtnText.color = textSelectColor;
            if (indicatorBg != null) indicatorBg.sprite = bgSelectSprite;
        }
    }

    public void SaveAndClose()
    {
        // 1. Ép vị trí xem trước quay trở về đúng cái skin đang được trang bị thực sự
        currentViewIndex = isBalloonTab ? selectedBalloonIndex : selectedProtectorIndex;
        
        // 2. Cập nhật lại giao diện (Ảnh, chữ SELECT/SELECTED) ngay lập tức
        UpdatePreview(); 

        // 3. Sau đó mới đóng Panel
        gameObject.SetActive(false); 
    }

    void ApplySkins()
    {
        // 1. Cập nhật cho Gameplay (nếu ông gán chung vào đây)
        if (playerBalloon != null) playerBalloon.sprite = balloonSkins[selectedBalloonIndex];
        if (playerProtector != null) playerProtector.sprite = protectorSkins[selectedProtectorIndex];

        // 2. Cập nhật cho UI màn hình chính (ĐÂY LÀ PHẦN MỚI)
        if (mainMenuBalloon != null) mainMenuBalloon.sprite = balloonSkins[selectedBalloonIndex];
        if (mainMenuProtector != null) mainMenuProtector.sprite = protectorSkins[selectedProtectorIndex];
    }

    // --- NÚT CHEAT CHO DEV ---
    public void UnlockAllCheat()
    {
        // 1. Quét qua và xóa sạch mọi điều kiện khóa của Bóng bay
        for (int i = 0; i < balloonConditions.Count; i++)
        {
            balloonConditions[i] = ""; 
        }

        // 2. Quét qua và xóa sạch mọi điều kiện khóa của Khiên
        for (int i = 0; i < protectorConditions.Count; i++)
        {
            protectorConditions[i] = ""; 
        }

        // 3. Bắt code vẽ lại toàn bộ lưới Grid để làm bay màu mấy cái icon ổ khóa
        InitializeGrid(balloonGrid, balloonSkins, balloonConditions, true);
        InitializeGrid(protectorGrid, protectorSkins, protectorConditions, false);

        // 4. Cập nhật lại giao diện chữ SELECT/SELECTED
        UpdatePreview();
        
        Debug.Log("MẬT MÃ ĂN GIAN: Đã mở khóa toàn bộ Skin!");
    }
}