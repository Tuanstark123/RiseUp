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
    private float lastVolume = 1f; 

    void Start()
    {
        lastVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
        isSoundOn = PlayerPrefs.GetInt("SoundOn", 1) == 1;
        isVibraOn = PlayerPrefs.GetInt("VibrationOn", 1) == 1;

        if (volumeSlider != null) 
        {
            // Tránh trigger sự kiện OnValueChanged lúc khởi tạo
            volumeSlider.SetValueWithoutNotify(isSoundOn ? lastVolume : 0);
        }
        AudioListener.volume = isSoundOn ? lastVolume : 0;

        UpdateUI();
    }

    // 1. Hàm cho Slider kéo tay
    public void OnSliderChanged(float value)
    {
        AudioListener.volume = value;

        if (value > 0)
        {
            lastVolume = value; // Chỉ nhớ âm lượng khi nó > 0
            PlayerPrefs.SetFloat("MusicVolume", value);
            isSoundOn = true;
        }
        else 
        {
            isSoundOn = false;
        }

        PlayerPrefs.SetInt("SoundOn", isSoundOn ? 1 : 0);
        UpdateUI();
    }

    // 2. Hàm cho Nút Bấm (Toggle)
    public void ToggleSound()
    {
        isSoundOn = !isSoundOn;
        PlayerPrefs.SetInt("SoundOn", isSoundOn ? 1 : 0);

        if (volumeSlider != null)
        {
            float targetValue = isSoundOn ? (lastVolume > 0.05f ? lastVolume : 1f) : 0f;
            volumeSlider.value = targetValue; // Lệnh này sẽ tự động gọi luôn hàm OnSliderChanged ở trên
        }
        else
        {
            AudioListener.volume = isSoundOn ? lastVolume : 0;
            UpdateUI();
        }
    }

    // 3. Hàm cho Nút Vibration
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