using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject settingsPanel;
    public GameObject skinsPanel;
    public GameObject rankPanel;
    public GameObject premiumPanel;

    [Header("Settings")]
    public string gameplaySceneName = "GameplayScene";

    // 1. Nút Play: Chuyển sang màn chơi
    public void PlayGame()
    {
        // Bạn có thể dùng SceneManager.LoadScene nếu muốn chuyển scene hoàn toàn
        // Hoặc đơn giản là tắt Menu Canvas và bật Logic Game lên
        SceneManager.LoadScene(gameplaySceneName);
    }

    // 2. Nút No Ads: Chuyển hướng thanh toán
    public void PurchaseNoAds()
    {
        Debug.Log("Redirecting to Store for No Ads...");

        // Với Android/iOS thực tế, bạn sẽ gọi IAP (In-App Purchase)
        // Ở đây tôi hướng dẫn cách mở một liên kết (giả định trang thanh toán/web)
        // Application.OpenURL("https://your-store-link.com");

        // Lưu ý: Nếu dùng Unity IAP, bạn sẽ gọi hàm BuyProductID("no_ads");
    }

    // 3. Các hàm gọi Panel tương ứng
    public void OpenSettings() => settingsPanel.SetActive(true);
    public void CloseSettings() => settingsPanel.SetActive(false);

    public void OpenSkins() => skinsPanel.SetActive(true);
    public void CloseSkins() => skinsPanel.SetActive(false);

    public void OpenRank() => rankPanel.SetActive(true);
    public void CloseRank() => rankPanel.SetActive(false);

    public void OpenPremium() => premiumPanel.SetActive(true);
    public void ClosePremium() => premiumPanel.SetActive(false);

    // 4. Thoát Game (Dành cho Android)
    public void QuitGame()
    {
        Application.Quit();
    }
}