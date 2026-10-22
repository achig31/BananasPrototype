using System; 
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
[DefaultExecutionOrder(-100)]
public class Conductor : MonoBehaviour
{
    [SerializeField] private SongChart chart;
    [SerializeField] private float startDelay = 2f;   // count-in before the song starts

    [Tooltip("Only used if the chart has no AudioClip: seconds to wait after the last note.")]
    [SerializeField] private float endPadding = 2f;

    private AudioSource musicSource;
    private double songStartDspTime;
    private double lastDspTime;
    private double lastDspSeenAtRealtime;
    private bool finished;

    public SongChart Chart => chart;
    public float SongTime { get; private set; }   // seconds; negative during the count-in
    public bool IsPlaying { get; private set; }

   public float SongLength
    {
        get
        {
            if (chart.song != null) return chart.song.length;
            if (chart.notes.Count > 0) return chart.notes[chart.notes.Count - 1].time + endPadding;
            return 0f;
        }
    }

    public event Action SongFinished;

    private void Awake()
    {
        musicSource = GetComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.loop = false;
    }

    private void Start()
    {
        StartSong();
    }

    public void StartSong()
    {
        musicSource.clip = chart.song;
        songStartDspTime = AudioSettings.dspTime + startDelay;
        musicSource.PlayScheduled(songStartDspTime);

        lastDspTime = AudioSettings.dspTime;
        lastDspSeenAtRealtime = Time.realtimeSinceStartupAsDouble;
        SongTime = -startDelay;
        IsPlaying = true;
        finished = false; 
    }

    private void Update()
    {
        if (!IsPlaying) return;

        // dspTime updates in chunks; fill the gaps with real time so motion is smooth
        double dsp = AudioSettings.dspTime;
        if (dsp != lastDspTime)
        {
            lastDspTime = dsp;
            lastDspSeenAtRealtime = Time.realtimeSinceStartupAsDouble;
        }
        double smoothDsp = lastDspTime + (Time.realtimeSinceStartupAsDouble - lastDspSeenAtRealtime);

        SongTime = (float)(smoothDsp - songStartDspTime);
        
        if (!finished && SongTime >= SongLength)
        {
            finished = true;
            SongFinished?.Invoke();
        }
    }
}