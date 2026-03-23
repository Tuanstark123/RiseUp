using UnityEngine;
using UnityEngine.UI;

// Đổi sang loại mở khóa phù hợp với game mới
public enum UnlockType { Balloon, Protector }

public class UnlockButton : MonoBehaviour
{
    [Header("Cấu hình Skin")]
    public UnlockType type;
    public int skinIndex; // Chỉ số index của skin trong danh sách SkinManager

    [Header("Giao diện thành phần")]
    public GameObject lockIcon;
    public Image blurOverlay;
    public Image skinDisplayImage; // Ảnh đại diện của Skin trên nút

    // Kết nối tới SkinManager để cập nhật sau khi xem Ads
    private SkinManager skinManager;

    private void Start()
    {
        skinManager = FindObjectOfType<SkinManager>();
        UpdateUI();
    }

    private void OnEnable()
    {
        UpdateUI();
    }

    public void OnClick()
    {
        // 1. Tạo ID định danh để lưu vào PlayerPrefs hoặc Firebase
        string skinID = (type == UnlockType.Balloon) ? "Balloon_" + skinIndex : "Protector_" + skinIndex;

        // Key này dùng để check Remote Config (nếu bạn có cài đặt trên Firebase)
        string logicConfigKey = "is_show_rw_skin";

        // 2. Gọi hệ thống quảng cáo
        if (UnlockSystemManager.Instance != null)
        {
            Sprite spriteToDisplay = (skinDisplayImage != null) ? skinDisplayImage.sprite : null;

            UnlockSystemManager.Instance.HandleUnlockFlow(skinID, logicConfigKey, spriteToDisplay, () =>
            {
                // CALLBACK: Chạy khi người chơi xem hết quảng cáo
                UnlockSuccess(skinID);
            });
        }
        else
        {
            // Nếu không có Ads Manager (để test), bấm là mở luôn
            UnlockSuccess(skinID);
        }
    }

    private void UnlockSuccess(string id)
    {
        // Lưu trạng thái mở khóa
        PlayerPrefs.SetInt("Unlock_" + id, 1);
        PlayerPrefs.Save();

        // Cập nhật lại giao diện nút hiện tại
        UpdateUI();

        // Ép SkinManager cập nhật lại danh sách (để mất icon ổ khóa trong Grid)
        if (skinManager != null)
        {
            // Trong SkinManager bạn đã có InitializeGrid, ta có thể gọi SelectSkin để mặc luôn
            skinManager.SelectSkin(skinIndex);

            // Nếu bạn muốn vẽ lại toàn bộ lưới để mất hết khóa:
            // skinManager.SwitchTab(type == UnlockType.Balloon); 
        }
    }

    public void UpdateUI()
    {
        string skinID = (type == UnlockType.Balloon) ? "Balloon_" + skinIndex : "Protector_" + skinIndex;
        bool isUnlocked = false;

        // Ưu tiên check qua SystemManager, nếu không có thì check PlayerPrefs
        if (UnlockSystemManager.Instance != null)
        {
            isUnlocked = UnlockSystemManager.Instance.IsItemUnlocked(skinID);
        }
        else
        {
            isUnlocked = PlayerPrefs.GetInt("Unlock_" + skinID, 0) == 1;
        }

        // Ẩn/Hiện icon khóa
        if (lockIcon != null) lockIcon.SetActive(!isUnlocked);
        if (blurOverlay != null) blurOverlay.enabled = !isUnlocked;
    }
}