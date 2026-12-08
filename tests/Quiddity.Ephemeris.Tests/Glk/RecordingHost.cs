using System.Text;
using Quiddity.Ephemeris.Glk;

namespace Quiddity.Ephemeris.Tests.Glk;

/// <summary>
/// A host for tests: it records every call the library makes as a line of text, answers
/// waits from a queue (stopping the run when the queue is empty), and can say yes to every
/// capability.
/// </summary>
internal sealed class RecordingHost(int width = 40, int height = 10, bool capable = false) : IGlkHost
{
    public int Width { get; set; } = width;

    public int Height { get; set; } = height;

    public int CellWidth { get; set; } = 1;

    public int CellHeight { get; set; } = 1;

    /// <summary>Every call, in order.</summary>
    public List<string> Log { get; } = [];

    /// <summary>The text printed to each window, by id.</summary>
    public Dictionary<int, StringBuilder> Text { get; } = [];

    /// <summary>The answers to waits, in order.</summary>
    public Queue<GlkHostEvent> Events { get; } = new();

    /// <summary>The answers to file prompts, in order.</summary>
    public Queue<string?> Files { get; } = new();

    /// <summary>The requests the library waited with.</summary>
    public List<GlkInputRequest> Requests { get; } = [];

    /// <summary>The last layout reported.</summary>
    public IReadOnlyList<GlkWindowInfo> Layout { get; private set; } = [];

    public List<string> Warnings { get; } = [];

    /// <summary>What a cancelled line request had typed so far.</summary>
    public string? Partial { get; set; }

    /// <summary>The appearance of every style, by style, or none.</summary>
    public Func<uint, GlkAppearance?> Appearances { get; set; } = _ => null;

    public bool CanDrawImages(uint wintype) => capable;

    public bool CanReportMouse(uint wintype) => capable;

    public bool CanReportHyperlinks(uint wintype) => capable;

    public bool CanPlaySounds => capable;

    public bool SupportsTimers => capable;

    public bool CanTypeKey(uint keycode) => capable || keycode == GlkConst.keycode_Return;

    public GlkAppearance? Appearance(int windowId, uint style) => Appearances(style);

    public void WindowOpened(GlkWindowInfo window) => Log.Add($"open {window.Id} type {window.Type} rock {window.Rock} parent {window.ParentId}");

    public void WindowClosed(int windowId) => Log.Add($"close {windowId}");

    public void Arranged(IReadOnlyList<GlkWindowInfo> windows)
    {
        Layout = windows;
        Log.Add("arranged " + string.Join(" ", windows.Select(w => $"{w.Id}@{w.Left},{w.Top}:{w.Width}x{w.Height}")));
    }

    public GlkWindowInfo Window(int id) => Layout.Single(w => w.Id == id);

    public void Print(int windowId, string text, uint style, uint link)
    {
        Log.Add($"print {windowId} style {style} link {link}: {text}");
        if (!Text.TryGetValue(windowId, out var sb))
            Text[windowId] = sb = new StringBuilder();
        sb.Append(text);
    }

    public string TextOf(int windowId) => Text.TryGetValue(windowId, out var sb) ? sb.ToString() : "";

    public void GridWrite(int windowId, int x, int y, string text, uint style, uint link) =>
        Log.Add($"grid {windowId} at {x},{y} style {style} link {link}: {text}");

    public void CursorMoved(int windowId, int x, int y) => Log.Add($"cursor {windowId} to {x},{y}");

    public void Cleared(int windowId) => Log.Add($"clear {windowId}");

    public void FlowBreak(int windowId) => Log.Add($"flow break {windowId}");

    public void ImageDrawn(int windowId, GlkImage image, int x, int y, int width, int height) =>
        Log.Add($"image {image.Number} ({image.Resource.ChunkType.Trim()} {image.Width}x{image.Height}) in {windowId} at {x},{y} size {width}x{height}");

    public bool ImageInline(int windowId, GlkImage image, uint alignment, int width, int height, uint link)
    {
        Log.Add($"inline image {image.Number} in {windowId} align {alignment} size {width}x{height} link {link}");
        return true;
    }

    public void RectFilled(int windowId, uint color, int left, int top, int width, int height) =>
        Log.Add($"fill {windowId} {color:X6} {left},{top} {width}x{height}");

    public void RectErased(int windowId, int left, int top, int width, int height) =>
        Log.Add($"erase {windowId} {left},{top} {width}x{height}");

    public void BackgroundColorSet(int windowId, uint color) => Log.Add($"background {windowId} {color:X6}");

    public void ChannelCreated(int channelId, uint volume) => Log.Add($"channel {channelId} volume {volume:X}");

    public void ChannelDestroyed(int channelId) => Log.Add($"destroy channel {channelId}");

    public bool PlaySound(int channelId, GlkResource sound, uint repeats)
    {
        Log.Add($"play {sound.Number} ({sound.ChunkType}) on {channelId} repeats {repeats}");
        return true;
    }

    public void StopSound(int channelId) => Log.Add($"stop {channelId}");

    public void PauseSound(int channelId, bool paused) => Log.Add($"pause {channelId} {paused}");

    public void SetVolume(int channelId, uint volume, uint duration) => Log.Add($"volume {channelId} {volume:X} over {duration}");

    /// <summary>Whether the story asked to be told of each sound's end, or each change of volume's, in order.</summary>
    public List<string> Notified { get; } = [];

    public bool PlaySound(int channelId, GlkResource sound, uint repeats, bool notify)
    {
        Notified.Add($"play {sound.Number} {notify}");
        return PlaySound(channelId, sound, repeats);
    }

    public void SetVolume(int channelId, uint volume, uint duration, bool notify)
    {
        Notified.Add($"volume {volume:X} {notify}");
        SetVolume(channelId, volume, duration);
    }

    public void SoundLoadHint(GlkResource sound, bool load) => Log.Add($"hint {sound.Number} {load}");

    public string? PromptForFile(uint usage, uint fmode)
    {
        Log.Add($"prompt usage {usage} mode {fmode}");
        return Files.Count > 0 ? Files.Dequeue() : null;
    }

    public string? LineInputCancelled(int windowId) => Partial;

    public void Warning(string message) => Warnings.Add(message);

    public GlkHostEvent WaitForInput(GlkInputRequest request)
    {
        Requests.Add(request);
        return Events.Count > 0 ? Events.Dequeue() : GlkHostEvent.Stop;
    }
}
