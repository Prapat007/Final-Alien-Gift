
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

public class MainMenuUI : MonoBehaviour
{
    [Header("Scene")]
    [SerializeField] private string gameSceneName = "GameScene";

    [Header("Setting Panel")]
    [SerializeField] private GameObject settingPanel;
    [SerializeField] private Slider volumeSlider;

    [Header("Video Player")]
    [SerializeField] private VideoPlayer menuVideoPlayer;

    private void Start()
    {
        settingPanel.SetActive(false);

        // โหลดระดับเสียงที่บันทึกไว้
        float savedVolume = PlayerPrefs.GetFloat("GameVolume", 1f);

        volumeSlider.value = savedVolume;

        // ปรับเสียง
        SetVolume(savedVolume);

        // เชื่อม Slider กับระบบเสียง
        volumeSlider.onValueChanged.AddListener(SetVolume);
    }

    public void PlayGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void OpenSetting()
    {
        settingPanel.SetActive(true);
    }

    public void CloseSetting()
    {
        settingPanel.SetActive(false);
    }

    public void SetVolume(float volume)
    {
        // ปรับเสียงเกมทั่วไป
        AudioListener.volume = volume;

        // ปรับเสียง Video Player
        if (menuVideoPlayer != null)
        {
            menuVideoPlayer.SetDirectAudioVolume(0, volume);
        }

        // บันทึกระดับเสียง
        PlayerPrefs.SetFloat("GameVolume", volume);
        PlayerPrefs.Save();
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
