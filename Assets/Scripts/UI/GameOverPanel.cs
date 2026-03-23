using UnityEngine;
using UnityEngine.UI;
using TMPro; // Đừng quên thư viện TextMeshPro
using System.Collections;
using UnityEngine.SceneManagement; // Cần cái này để quay về màn hình chính

public class GameOverPanel : MonoBehaviour
{
    [Header("--- References ---")]
    public Image timerFillImage;     // Kéo cái TimerFillImage vào đây
    public TextMeshProUGUI countdownText; // Kéo cái CountdownText vào đây
    public GameObject noThanksButton; // --- BIẾN MỚI: Kéo nút NoThanks vào đây ---
    public float countdownTime = 10f; // Thời gian đếm ngược (10 giây)

    private float currentTime;
    private Coroutine timerCoroutine;

    // --- HÀM MỞ BẢNG GAME OVER (Gọi từ GameManager) ---
    public void OpenPanel()
    {
        gameObject.SetActive(true); // Bật panel lên

        // Bắt đầu đếm ngược
        if (timerCoroutine != null) StopCoroutine(timerCoroutine);
        timerCoroutine = StartCoroutine(StartCountdownRoutine());
    }

    // --- COROUTINE ĐẾM NGƯỢC THẦN THÁNH ---
    IEnumerator StartCountdownRoutine()
    {
        currentTime = countdownTime;

        // --- MỚI MỞ BẢNG THÌ GIẤU NÚT "NO THANKS" ĐI ---
        if (noThanksButton != null) noThanksButton.SetActive(false);

        while (currentTime > 0)
        {
            countdownText.text = Mathf.CeilToInt(currentTime).ToString();
            timerFillImage.fillAmount = currentTime / countdownTime;

            // --- KHI THỜI GIAN XUỐNG CÒN 7 GIÂY THÌ CHO NÚT HIỆN RA ---
            if (currentTime <= 7f && noThanksButton != null)
            {
                noThanksButton.SetActive(true);
            }

            currentTime -= Time.deltaTime;
            yield return null; 
        }

        Debug.Log("THỜI GIAN ĐÃ HẾT!");
        countdownText.text = "0";
        timerFillImage.fillAmount = 0f;

        yield return new WaitForSeconds(0.5f);
        GoToMainMenu(); // Tự động nhảy về
    }

    // --- HÀM CHO NÚT "NO, THANKS" ---
    public void GoToMainMenu()
    {
        if (timerCoroutine != null) StopCoroutine(timerCoroutine);
        
        // --- ĐÃ SỬA: Đổi đúng tên Scene màn hình chính của ông ---
        SceneManager.LoadScene("Main scene"); 
    }

    // --- HÀM CHO NÚT "WATCH VIDEO" (Dự phòng cho mai sau) ---
    public void WatchVideoContinue()
    {
        if (timerCoroutine != null) StopCoroutine(timerCoroutine);
        Debug.Log("CHỨC NĂNG QUẢNG CÁO CHƯA LÀM :D");
        // Gọi code quảng cáo ở đây
    }
}