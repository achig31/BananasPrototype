using TMPro;
using UnityEngine;

public class ScoreScreenManager : MonoBehaviour
{
    [SerializeField] private TMP_Text rankText;
    [SerializeField] private TMP_Text scoreText;

    [Header("Preview (test without playing a song)")]
    [SerializeField] private bool usePreview = false;
    [SerializeField] private BananaType previewRank = BananaType.Golden;
    [SerializeField] private int previewScore = 12345;

    private void Start()
    {
        BananaType rank = usePreview ? previewRank : GameSession.Rank;
        int score = usePreview ? previewScore : GameSession.FinalScore;

        rankText.text = $"{rank} Banana";
       scoreText.text = score.ToString();
    }
}