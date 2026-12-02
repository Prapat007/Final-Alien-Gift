
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ResultStarUI : MonoBehaviour
{
    [SerializeField] private Image[] starImages;
    [SerializeField] private Sprite filledStar;
    [SerializeField] private Sprite emptyStar;

    private void Start()
    {
        int stars = QuestResult.stars;

        for (int i = 0; i < starImages.Length; i++)
        {
            if (starImages[i] == null)
                continue;

            if (i < stars)
            {
                starImages[i].sprite = filledStar;
            }
            else
            {
                starImages[i].sprite = emptyStar;
            }
        }
    }

    public void Replay()
    {
        Debug.Log("Replay Button Clicked!");

        QuestResult.stars = 0;

        SceneManager.LoadScene("MainMenu");
    }
}
