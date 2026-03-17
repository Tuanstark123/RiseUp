using UnityEngine;
using UnityEngine.UI;

public class SettingsController : MonoBehaviour
{
    [Header("--- Sound & Slider ---")]
    public Slider volumeSlider;
    public Image soundBtnImage;
    public Sprite soundOnSprite;
    public Sprite soundOffSprite;

    [Header("--- Vibration ---")]
    public Image vibraBtnImage;
    public Sprite vibraOnSprite;
    public Sprite vibraOffSprite;

    [Header("--- Links ---")]
    public string privacyURL = "https://yourlink.com/privacy";

    private bool isSoundOn = true;
    private bool isVibraOn = true;
    private float lastVolume = 1f; // Biến phụ để nhớ âm lượng cũ

    void Start()
    {
        // Khôi phục giá trị cũ
        lastVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
        isSoundOn = PlayerPrefs.GetInt("SoundOn", 1) == 1;
        isVibraOn = PlayerPrefs.GetInt("VibrationOn", 1) == 1;

        // Cập nhật Slider
        if (volumeSlider != null) volumeSlider.value = isSoundOn ? lastVolume : 0;
        AudioListener.volume = isSoundOn ? lastVolume : 0;

        UpdateUI();
    }

    // 1. Hàm cho Slider (On Value Changed)
    public void OnSliderChanged(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("MusicVolume", value);

        // Nếu người chơi tự kéo slider về 0, cập nhật trạng thái icon luôn
        if (value > 0)
        {
            lastVolume = value;
            isSoundOn = true;
        }
        else isSoundOn = false;

        PlayerPrefs.SetInt("SoundOn", isSoundOn ? 1 : 0);
        UpdateUI();
    }

    // 2. Hàm cho Nút Sound (Bấm vào cái Loa) - ĐÃ SỬA TÍ NÀY
    public void ToggleSound()
    {
        isSoundOn = !isSoundOn;
        PlayerPrefs.SetInt("SoundOn", isSoundOn ? 1 : 0);

        if (volumeSlider != null)
        {
            // Nếu bật: kéo về mức cũ. Nếu tắt: kéo về 0.
            volumeSlider.value = isSoundOn ? (lastVolume > 0.1f ? lastVolume : 1f) : 0;
        }

        AudioListener.volume = isSoundOn ? volumeSlider.value : 0;

        UpdateUI();
    }

    // 3. Hàm cho Nút Vibration (Giữ nguyên)
    public void ToggleVibration()
    {
        isVibraOn = !isVibraOn;
        PlayerPrefs.SetInt("VibrationOn", isVibraOn ? 1 : 0);

        if (isVibraOn)
        {
#if UNITY_ANDROID || UNITY_IOS
            Handheld.Vibrate();
#endif
        }
        UpdateUI();
    }

    // 4. Hàm cho Nút Chính sách (Privacy) (Giữ nguyên)
    public void OpenPrivacy()
    {
        Application.OpenURL(privacyURL);
    }

    void UpdateUI()
    {
        if (soundBtnImage != null)
            soundBtnImage.sprite = isSoundOn ? soundOnSprite : soundOffSprite;

        if (vibraBtnImage != null)
            vibraBtnImage.sprite = isVibraOn ? vibraOnSprite : vibraOffSprite;
    }
}