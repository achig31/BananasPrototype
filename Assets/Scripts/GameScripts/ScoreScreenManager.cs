using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class ScoreScreenManager : MonoBehaviour
{
    [Serializable]
    private class RankArt
    {
        [HideInInspector] public string name;   
        [HideInInspector] public BananaType rank;

        public Sprite sprite;
        public bool rotate;
        [TextArea] public string description;
    }

    [SerializeField] private TMP_Text rankText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text descriptionText;

    [Header("Rank art")]
    [SerializeField] private List<RectTransform> rankArtSpots = new List<RectTransform>();

    [SerializeField] private List<RankArt> rankArt = new List<RankArt>();

    [Header("Rotation Animation")]
    [SerializeField] private float rotateAngle = 40f;
    [SerializeField] private float rotateFPS = 2f;

    [Header("Golden Banana Animation")]
    [SerializeField] private List<Sprite> goldenFrames = new List<Sprite>();
    [SerializeField] private float goldenFPS = 12f;

    [Header("Debugging (preview test without playing a song)")]
    [SerializeField] private bool usePreview = false;
    [SerializeField] private BananaType previewRank = BananaType.Golden;
    [SerializeField] private int previewScore = 12345;

    private const string ArtObjectName = "RankArt";

    private readonly List<Image> artImages = new List<Image>();
    private RankArt current;
    private float animStartTime;

    private void Start()
    {
        BananaType rank = usePreview ? previewRank : GameSession.Rank;
        int score = usePreview ? previewScore : GameSession.FinalScore;

        rankText.text = $"{rank} Banana";
        scoreText.text = score.ToString();

        ShowRankArt(rank);

        if (descriptionText != null)
        {
            descriptionText.text = current != null ? current.description : "";
        }
    }

    private void ShowRankArt(BananaType rank)
    {
        current = rankArt.Find(e => e.rank == rank);
        animStartTime = Time.unscaledTime;

        bool hasArt = current != null && (current.sprite != null || HasFrames(current));
        if (!hasArt)
        {
            Debug.LogWarning($"No rank art assigned for {rank}.", this);
        }

        artImages.Clear();
        foreach (RectTransform spot in rankArtSpots)
        {
            if (spot == null) continue;

            Image image = GetOrCreateImage(spot);
            image.enabled = hasArt;
            artImages.Add(image);
        }

        if (hasArt) UpdateArt();
    }

    private void Update()
    {
        if (current != null && artImages.Count > 0) UpdateArt();
    }

    private void UpdateArt()
    {
        float elapsed = Time.unscaledTime - animStartTime;

        Sprite sprite = current.sprite;
        if (HasFrames(current))
        {
            int frame = Mathf.FloorToInt(elapsed * goldenFPS) % goldenFrames.Count;
            sprite = goldenFrames[frame];
        }

        float angle = 0f;
        if (current.rotate && Mathf.FloorToInt(elapsed * rotateFPS) % 2 == 1)
        {
            angle = rotateAngle;
        }

        foreach (Image image in artImages)
        {
            image.sprite = sprite;
            image.rectTransform.localRotation = Quaternion.Euler(0f, 0f, angle);
        }
    }

    // Only Golden uses frames.
    private bool HasFrames(RankArt entry)
    {
        return entry.rank == BananaType.Golden
            && goldenFrames != null && goldenFrames.Count > 0 && goldenFPS > 0f;
    }

    // Draws the art in a child Image that fills the spot, so the spot itself can stay an empty object.
    private static Image GetOrCreateImage(RectTransform spot)
    {
        Transform existing = spot.Find(ArtObjectName);
        if (existing != null && existing.TryGetComponent(out Image found))
        {
            return found;
        }

        var go = new GameObject(ArtObjectName, typeof(RectTransform), typeof(Image));
        var rect = (RectTransform)go.transform;
        rect.SetParent(spot, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image image = go.GetComponent<Image>();
        image.preserveAspect = true;
        image.raycastTarget = false;
        return image;
    }

    // Keeps the list at exactly one entry per rank, in enum order, whenever the Inspector changes.
    private void OnValidate()
    {
        var ranks = (BananaType[])Enum.GetValues(typeof(BananaType));
        var sorted = new List<RankArt>(ranks.Length);

        foreach (BananaType rank in ranks)
        {
            RankArt entry = rankArt.Find(e => e != null && e.rank == rank) ?? new RankArt { rank = rank };
            entry.name = rank.ToString();
            sorted.Add(entry);
        }

        rankArt = sorted;
    }
}
