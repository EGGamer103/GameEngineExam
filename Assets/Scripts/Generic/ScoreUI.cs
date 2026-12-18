using DG.Tweening;
using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;

    [Header("Text Animation")]
    [SerializeField] private float scale = 0.25f;
    [SerializeField] private float wobble = 10f;
    [SerializeField] private float duration = 0.2f;

    private void Start()
    {
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.onScoreChanged += UpdateScore;
            UpdateScore(ScoreManager.Instance.currentScore);
        }
    }

    private void OnDestroy()
    {
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.onScoreChanged -= UpdateScore;
        }
        scoreText.transform.DOKill();
    }

    private void UpdateScore(int newScore)
    {
        scoreText.text = "Score:" + newScore.ToString();
        if (newScore > 0)
        {
            scoreText.transform.DOComplete();
            scoreText.transform.DOPunchScale(Vector3.one * scale, duration, 1, 0.5f);
            float randomDirection = Random.value > 0.5 ? 1f : -1f;
            scoreText.transform.DOPunchRotation(new Vector3(0f, 0f, wobble * randomDirection), duration, 6, 0.6f);
        }
    }
}
