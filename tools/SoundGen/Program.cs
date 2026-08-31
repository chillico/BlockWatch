// Generates the alert chime as a self-contained WAV.
//
// Why not a Windows system sound: SystemSounds plays whatever the user's sound scheme
// maps the event to. On a default Windows 11 machine that is Windows Background.wav - a
// soft ambient cue 2.4 seconds long - and on a machine with sounds turned off it is
// silence. Neither is any use for "tell me I have four minutes to grab a block while I am
// away from the desk with headphones on".
//
// A two-tone pattern repeated three times is used because an alternating pair cuts
// through other audio far better than a single pitch, which the ear blends into music.

const int SampleRate = 44100;
const double Amplitude = 0.45;      // loud enough to hear over other audio, short of clipping
const double ToneSeconds = 0.13;
const double GapSeconds = 0.12;
const double FadeSeconds = 0.008;   // stops the clicks you get from starting mid-waveform
const int Repeats = 3;

double[] pattern = { 987.77, 1318.51 };   // B5 then E6

var samples = new List<short>();

void AppendTone(double frequency, double seconds)
{
    int count = (int)(SampleRate * seconds);
    int fade = Math.Max(1, (int)(SampleRate * FadeSeconds));
    for (int i = 0; i < count; i++)
    {
        double t = (double)i / SampleRate;

        // Fundamental plus a quieter octave, which reads as a chime rather than a buzz.
        double wave = Math.Sin(2 * Math.PI * frequency * t)
                    + 0.3 * Math.Sin(4 * Math.PI * frequency * t);
        wave /= 1.3;

        double envelope = 1.0;
        if (i < fade) envelope = (double)i / fade;
        else if (i > count - fade) envelope = (double)(count - i) / fade;

        samples.Add((short)(wave * envelope * Amplitude * short.MaxValue));
    }
}

void AppendSilence(double seconds)
{
    for (int i = 0; i < (int)(SampleRate * seconds); i++) samples.Add(0);
}

for (int r = 0; r < Repeats; r++)
{
    foreach (double f in pattern) AppendTone(f, ToneSeconds);
    if (r < Repeats - 1) AppendSilence(GapSeconds);
}

string outPath = args.Length > 0 ? args[0] : "chime.wav";
using (var fs = File.Create(outPath))
using (var w = new BinaryWriter(fs))
{
    int dataBytes = samples.Count * 2;

    w.Write("RIFF"u8);                    // RIFF header
    w.Write(36 + dataBytes);
    w.Write("WAVE"u8);

    w.Write("fmt "u8);                    // format chunk: 16-bit mono PCM
    w.Write(16);
    w.Write((short)1);
    w.Write((short)1);
    w.Write(SampleRate);
    w.Write(SampleRate * 2);
    w.Write((short)2);
    w.Write((short)16);

    w.Write("data"u8);
    w.Write(dataBytes);
    foreach (short s in samples) w.Write(s);
}

Console.WriteLine($"wrote {Path.GetFullPath(outPath)}");
Console.WriteLine($"  {samples.Count} samples, {samples.Count / (double)SampleRate:0.00} s, {new FileInfo(outPath).Length:n0} bytes");
