using UnityEngine;

public class GameOverController : MonoBehaviour
{
    [SerializeField] private Conductor conductor;
    [SerializeField] private HitJudge judge;
    [SerializeField] private BananaRank bananaRank;    
    [SerializeField] private SceneTransition transition;   // Manual mode, delay = 3

    private bool isOver;

    private void OnEnable()
    {
        conductor.SongFinished += TriggerGameOver;
    }

    private void OnDisable()
    {
        conductor.SongFinished -= TriggerGameOver;
    }

    public void TriggerGameOver()
    {
        if (isOver) return;
        isOver = true;

        GameSession.FinalScore = judge.Score;

        GameSession.PerfectCount = judge.PerfectCount;
        GameSession.EarlyCount = judge.EarlyCount;
        GameSession.LateCount = judge.LateCount;
        GameSession.TotalNotes = judge.TotalNotes;

         GameSession.Rank = bananaRank.Evaluate(
            judge.PerfectCount, judge.EarlyCount, judge.LateCount, judge.TotalNotes);
            
        transition.GoToNextScene();
    }
}