using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct ChartNote
{
    public float time;               // seconds from the start of the song when the banana should be hit
    [Range(0, 3)] public int lane;   // 0 Red, 1 Blue, 2 Green, 3 Yellow
}

[CreateAssetMenu(fileName = "NewSongChart", menuName = "Rhythm/Song Chart")]
public class SongChart : ScriptableObject
{
    public AudioClip song;
    public List<ChartNote> notes = new List<ChartNote>();   // sorted by time

    [Header("MIDI import")]
    [Tooltip("The .mid file renamed to .bytes so Unity imports it as a TextAsset")]
    public TextAsset midiFile;

    // Right-click the component header in the Inspector > "Import Notes From MIDI".
    [ContextMenu("Import Notes From MIDI")]
    private void ImportFromMidi()
    {
        if (midiFile == null)
        {
            Debug.LogError("Assign the Midi File first.", this);
            return;
        }

        notes.Clear();
        foreach (float time in MidiReader.ReadNoteTimes(midiFile.bytes))   
        {
            notes.Add(new ChartNote { time = time, lane = Random.Range(0, 4) });
        }

        MarkDirty();
        Debug.Log($"Imported {notes.Count} notes from MIDI.", this);
    }

    private void MarkDirty()
    {
#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
#endif
    }
}