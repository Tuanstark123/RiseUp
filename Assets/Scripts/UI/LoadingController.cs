using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class MinimalLoading : MonoBehaviour
{
    public Slider loadingSlider; // Kéo Slider vào đây
    public string sceneToLoad = "Gameplay";

    void Start()
    {
        // Bắt đầu tải ngay khi mở app
        StartCoroutine(LoadAsync());
    }

    IEnumerator LoadAsync()
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneToLoad);
        operation.allowSceneActivation = false;

        while (!operation.isDone)
        {
            // Tính toán tiến trình từ 0 đến 1
            float progress = Mathf.Clamp01(operation.progress / 0.9f);

            // Cập nhật thanh slider
            if (loadingSlider != null)
            {
                loadingSlider.value = progress;
            }

            // Khi load xong hoàn toàn (0.9 trong Unity tương đương 100%)
            if (operation.progress >= 0.9f)
            {
                // Đợi một chút cho mượt rồi vào game
                yield return new WaitForSeconds(0.2f);
                operation.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}