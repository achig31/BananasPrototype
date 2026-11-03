// Small static holder so the score survives the scene change to the score screen
public static class GameSession
{
    public static int FinalScore;

     public static int PerfectCount;
    public static int EarlyCount;
    public static int LateCount;
    public static int TotalNotes;

    public static BananaType Rank;

    public static int HitCount => PerfectCount + EarlyCount + LateCount;
    public static int MissedCount => TotalNotes - HitCount;
    public static float HitRate => TotalNotes > 0 ? (float)HitCount / TotalNotes : 0f;
    public static float PerfectRate => TotalNotes > 0 ? (float)PerfectCount / TotalNotes : 0f;
}