using System;
using System.Collections.Generic;

// Minimal Standard MIDI File reader. Returns the time (in seconds) of every note-on event.
public static class MidiReader
{
    public static List<float> ReadNoteTimes(byte[] d)
    {
        int p = 0;
        if (ReadString(d, ref p, 4) != "MThd") throw new Exception("Not a MIDI file.");

        int headerLen = ReadInt32(d, ref p);
        ReadInt16(d, ref p);                       // format (unused)
        int trackCount = ReadInt16(d, ref p);
        int division = ReadInt16(d, ref p);        // ticks per quarter note
        p += headerLen - 6;

        if ((division & 0x8000) != 0) throw new Exception("SMPTE-timed MIDI is not supported.");

        var tempos = new List<(long tick, int mpq)>();   // mpq = microseconds per quarter note
        var noteTicks = new List<long>();

        for (int t = 0; t < trackCount; t++)
        {
            string id = ReadString(d, ref p, 4);
            int len = ReadInt32(d, ref p);
            int end = p + len;
            if (id != "MTrk") { p = end; continue; }

            long tick = 0;
            int status = 0;

            while (p < end)
            {
                tick += ReadVarLen(d, ref p);
                int b = d[p];

                if (b == 0xFF)   // meta event
                {
                    p++;
                    int type = d[p++];
                    int mlen = ReadVarLen(d, ref p);
                    if (type == 0x51 && mlen == 3)
                        tempos.Add((tick, (d[p] << 16) | (d[p + 1] << 8) | d[p + 2]));
                    p += mlen;
                }
                else if (b == 0xF0 || b == 0xF7)   // sysex
                {
                    p++;
                    int slen = ReadVarLen(d, ref p);
                    p += slen;
                }
                else   // channel event (with running-status support)
                {
                    if (b >= 0x80) { status = b; p++; }
                    int type = status & 0xF0;
                    p++;   // first data byte (the pitch, which we don't need)
                    int velocity = 0;
                    if (type != 0xC0 && type != 0xD0) velocity = d[p++];

                    if (type == 0x90 && velocity > 0) noteTicks.Add(tick);   // note on (velocity 0 = note off)
                }
            }
            p = end;
        }

        // Build tempo map
        tempos.Sort((a, b) => a.tick.CompareTo(b.tick));
        if (tempos.Count == 0 || tempos[0].tick > 0) tempos.Insert(0, (0, 500000));   // default 120 BPM

        double SecondsAt(long tick)
        {
            double sec = 0;
            for (int i = 0; i < tempos.Count; i++)
            {
                long segStart = tempos[i].tick;
                long segEnd = i + 1 < tempos.Count ? tempos[i + 1].tick : long.MaxValue;
                if (tick <= segStart) break;
                long span = Math.Min(tick, segEnd) - segStart;
                sec += span * (tempos[i].mpq / 1000000.0) / division;
                if (tick <= segEnd) break;
            }
            return sec;
        }

        var times = new List<float>();
        foreach (long tick in noteTicks)
            times.Add((float)SecondsAt(tick));

        times.Sort();
        return times;
    }

    private static string ReadString(byte[] d, ref int p, int n)
    {
        string s = System.Text.Encoding.ASCII.GetString(d, p, n);
        p += n;
        return s;
    }

    private static int ReadInt32(byte[] d, ref int p)
    {
        int v = (d[p] << 24) | (d[p + 1] << 16) | (d[p + 2] << 8) | d[p + 3];
        p += 4;
        return v;
    }

    private static int ReadInt16(byte[] d, ref int p)
    {
        int v = (d[p] << 8) | d[p + 1];
        p += 2;
        return v;
    }

    private static int ReadVarLen(byte[] d, ref int p)
    {
        int v = 0;
        while (true)
        {
            int b = d[p++];
            v = (v << 7) | (b & 0x7F);
            if ((b & 0x80) == 0) break;
        }
        return v;
    }
}