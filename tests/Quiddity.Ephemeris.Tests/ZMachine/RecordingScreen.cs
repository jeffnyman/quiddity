// Derived from Rezrov: tests/Rezrov.Tests/RecordingScreen.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

using System.Text;
using Quiddity.Ephemeris.ZMachine.Input;
using Quiddity.Ephemeris.ZMachine.Screen;

namespace Quiddity.Ephemeris.Tests.ZMachine;

/// <summary>
/// A screen for tests: a fixed grid of any size that records what the
/// model sends to the lower window, run by run, and counts the rest,
/// along with every notification the model gives.
/// </summary>
internal sealed class RecordingScreen : IScreen
{
    private readonly StringBuilder _text = new();

    public RecordingScreen(int width = 80, int height = 24, ScreenCapabilities? capabilities = null)
    {
        Width = width;
        Height = height;
        Capabilities = capabilities ?? (ScreenCapabilities.Colors | ScreenCapabilities.Bold | ScreenCapabilities.Italic
            | ScreenCapabilities.FixedPitch | ScreenCapabilities.FixedGrid);
    }

    public int Width { get; }

    public int Height { get; }

    public ScreenCapabilities Capabilities { get; }

    public ScreenColor DefaultForeground { get; init; } = ScreenColor.White;

    public ScreenColor DefaultBackground { get; init; } = ScreenColor.Blue;

    /// <summary>Characters this screen refuses to show.</summary>
    public HashSet<char> Unprintable { get; } = [];

    /// <summary>Every run sent to the lower window, in order.</summary>
    public List<(string Text, TextAttributes Attributes)> Runs { get; } = [];

    /// <summary>
    /// The lower window's text with newlines, as a whole.
    /// </summary>
    public string Text => _text.ToString();

    /// <summary>The lower window's text split into lines.</summary>
    public string[] Lines => Text.Split('\n');

    public int MorePrompts { get; private set; }

    public int LowerErasures { get; private set; }

    public int LineErasures { get; private set; }

    public int UpperWindowUpdates { get; private set; }

    /// <summary>
    /// The model as it was at the last upper window update.
    /// </summary>
    public ScreenModel? LastModel { get; private set; }

    /// <summary>
    /// Every notification beyond the lower window's text, in order, as
    /// a short description.
    /// </summary>
    public List<string> Events { get; } = [];

    /// <summary>Every line request the model announced.</summary>
    public List<LineInputRequest> LineRequests { get; } = [];

    public bool CanPrint(char character) => !Unprintable.Contains(character);

    public void Print(string text, TextAttributes attributes)
    {
        Runs.Add((text, attributes));
        _text.Append(text);
    }

    public void NewLine() => _text.Append('\n');

    public void EraseLowerWindow(ScreenColor background)
    {
        LowerErasures++;
        _text.Clear();
    }

    public void EraseToEndOfLine(ScreenColor background) => LineErasures++;

    public void MorePrompt() => MorePrompts++;

    public void UpdateUpperWindow(ScreenModel model)
    {
        UpperWindowUpdates++;
        LastModel = model;
    }

    public void WindowSplit(int lines) => Events.Add($"split {lines}");

    public void WindowSelected(int window) => Events.Add($"window {window}");

    public void UpperCursorMoved(int row, int column) => Events.Add($"cursor {row},{column}");

    public void UpperPrinted(int row, int column, char character, TextAttributes attributes) =>
        Events.Add($"upper {row},{column} {character}");

    public void WindowErased(int window) => Events.Add($"erase {window}");

    public void UpperLineErased(int row, int column) => Events.Add($"erase line {row},{column}");

    public void BufferModeChanged(bool buffering) => Events.Add($"buffer {(buffering ? "on" : "off")}");

    public void LineRequested(LineInputRequest request)
    {
        LineRequests.Add(request);
        Events.Add("line requested");
    }

    public void LineRead(LineInput line, bool fromFile) => Events.Add(fromFile ? "line read from file" : "line read");

    public void KeyRequested(InputTimer? timer) => Events.Add("key requested");

    public void KeyRead(ushort key) => Events.Add($"key read {key}");

    public void GameEnded() => Events.Add("ended");
}
