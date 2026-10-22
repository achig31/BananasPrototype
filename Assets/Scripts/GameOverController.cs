using UnityEngine;

public class GameOverController : MonoBehaviour
{
    [SerializeField] private Conductor conductor;
    [SerializeField] private HitJudge judge;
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
        transition.GoToNextScene();
    }
}