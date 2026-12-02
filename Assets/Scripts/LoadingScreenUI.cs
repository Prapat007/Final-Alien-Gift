
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;


public class LoadingScreenUI : MonoBehaviour
{
    [Header("Logo Fade")]
    [SerializeField] private CanvasGroup logoGroup;
    [SerializeField] private float fadeDuration = 1.5f;
    [SerializeField] private float logoWaitTime = 1f;

    [Header("Download Panel")]
    [SerializeField] private CanvasGroup downloadGroup;

    [Header("UI")]
    [SerializeField] private Image barFill;


    [Header("Text")]
    [SerializeField] private TMP_Text percentText;
    [SerializeField] private TMP_Text detailText;

    [Header("Loading")]
    [SerializeField] private float smoothSpeed = 0.5f;

    private float targetProgress;
    private float currentProgress;


    private void Start()
    {
        // เริ่มต้นให้ Logo แสดงก่อน
        logoGroup.alpha = 0f;
        logoGroup.gameObject.SetActive(true);

        // ซ่อนหน้า Download ไว้ก่อน
        downloadGroup.alpha = 0f;
        downloadGroup.gameObject.SetActive(true);

        // เริ่มโหลดตามลำดับ
        StartCoroutine(LoadingSequence());
    }

    private void Update()
    {
        // หลอดโหลดค่อย ๆ เพิ่ม
        currentProgress = Mathf.MoveTowards(
            currentProgress,
            targetProgress,
            smoothSpeed * Time.deltaTime
        );

        // อัปเดตหลอด
        barFill.fillAmount = currentProgress;

        // อัปเดตเปอร์เซ็นต์
        percentText.text =
            Mathf.RoundToInt(currentProgress * 100f) + "%";

    }

    public void SetProgress(float progress, string message)
    {
        targetProgress = Mathf.Clamp01(progress);

        detailText.text = message;
    }

    private IEnumerator LoadingSequence()
    {
        // 1. Logo Fade In
        yield return StartCoroutine(
            FadeCanvasGroup(logoGroup, 0f, 1f)
        );

        // 2. แสดง Logo ค้างไว้
        yield return new WaitForSeconds(logoWaitTime);

        // 3. Logo Fade Out
        yield return StartCoroutine(
            FadeCanvasGroup(logoGroup, 1f, 0f)
        );

        logoGroup.gameObject.SetActive(false);

        // 4. แสดงหน้า Download
        yield return StartCoroutine(
            FadeCanvasGroup(downloadGroup, 0f, 1f)
        );

        // 5. เริ่มโหลดข้อมูลเกม
        yield return StartCoroutine(LoadGameData());

        // 6. รอให้หลอดโหลดเต็มจริง
        // รอให้หลอดโหลดเต็ม
        while (currentProgress < 1f)
        {
            yield return null;
        }

        yield return new WaitForSeconds(1f);

        Debug.Log("Loading complete! Going to MainMenu");
         
        // เปลี่ยน Scene
        SceneManager.LoadScene("MainMenu");
    }

    private IEnumerator LoadGameData()
    {
        // โหลดข้อมูลตัวละคร
        SetProgress(
            0.25f,
            "Loading Character ..."
        );

        yield return new WaitForSeconds(2f);


        // โหลดข้อมูล NPC
        SetProgress(
            0.50f,
            "Loading NPC ..."
        );

        yield return new WaitForSeconds(2f);


        // โหลดข้อมูล Inventory
        SetProgress(
            0.75f,
            "Loading Inventory..."
        );

        yield return new WaitForSeconds(2f);


        // โหลดข้อมูลเกมเสร็จ
        SetProgress(
            1f,
            "Loading Finish!!"
        );
    }

    private IEnumerator FadeCanvasGroup(
        CanvasGroup group,
        float startAlpha,
        float targetAlpha)
    {
        group.alpha = startAlpha;

        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;

            float progress = timer / fadeDuration;

            group.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                progress
            );

            yield return null;
        }

        group.alpha = targetAlpha;
    }
}
