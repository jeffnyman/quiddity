// Derived from Rezrov: tests/Rezrov.Tests/InterpreterSoundTests.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

using Quiddity.Ephemeris.ZMachine;
using Quiddity.Ephemeris.ZMachine.Execution;
using Quiddity.Ephemeris.ZMachine.Sound;
using static Quiddity.Ephemeris.Tests.ZMachine.Assembler;

namespace Quiddity.Ephemeris.Tests.ZMachine;

/// <summary>
/// The sound_effect opcode in the interpreter: the bleeps, sampled sounds
/// refused, and the header bits.
/// </summary>
public partial class InterpreterTests
{
    [Fact]
    public void BleepsTakeOneOperandOrNone()
    {
        var sound = new RecordingSound();
        var run = Execute(
            new Assembler()
                .Variable(Op.SoundEffect, true, Small(1))
                .Variable(Op.SoundEffect, true, Small(2))
                .Variable(Op.SoundEffect, true)
                .Variable(Op.SoundEffect, true, Small(1), Small(2))
                .Quit(),
            options: new InterpreterOptions { Sound = sound });

        // [zm op:sound_effect] No operands means bleep 1, and a bleep
        // with more operands is a mistake that still bleeps.
        Assert.Equal([1, 2, 1, 1], sound.Bleeps);
        Assert.Contains("sound_effect", Assert.Single(run.Interpreter.RuntimeErrors));
    }

    [Fact]
    public void SampledSoundsAreReportedAsMissing()
    {
        var sound = new RecordingSound();
        var run = Execute(
            new Assembler()
                .Variable(Op.SoundEffect, true, Small(3), Small(1))
                .Variable(Op.SoundEffect, true, Small(4), Small(2), Large(0x0208))
                .Quit(),
            options: new InterpreterOptions { Sound = sound });

        // [zm 9.1.2] Nothing beyond a bleep can be played, and a game
        // that asks anyway is told so.
        Assert.Empty(sound.Bleeps);
        Assert.Equal(2, run.Interpreter.RuntimeErrors.Count);
        Assert.Contains("no sound 3", run.Interpreter.RuntimeErrors[0]);
        Assert.Contains("no sound 4", run.Interpreter.RuntimeErrors[1]);
    }

    [Fact]
    public void StoppingOrFinishingASoundIsNothingToReport()
    {
        var run = Execute(
            new Assembler()
                .Variable(Op.SoundEffect, true, Small(3), Small(3))
                .Variable(Op.SoundEffect, true, Small(3), Small(4))
                .Variable(Op.SoundEffect, true, Small(0), Small(3))
                .Quit());

        Assert.Empty(run.Interpreter.RuntimeErrors);
    }

    [Fact]
    public void AMissingEffectIsReported()
    {
        var run = Execute(
            new Assembler()
                .Variable(Op.SoundEffect, true, Small(3), Small(7))
                .Quit());

        Assert.Contains("effect 7", Assert.Single(run.Interpreter.RuntimeErrors));
    }

    [Fact]
    public void TheHeaderSaysSoundEffectsAreUnavailable()
    {
        var story = new Story(ZMachineVersion.V5);
        story.PutWord(0x10, 0x0080);

        // [zm 9.1.2] Bit 7 of Flags 2 is cleared, whatever the host's
        // bleeps can do.
        var interpreter = new Interpreter(
            new ZMemory(story.Bytes),
            new RecordingScreen(),
            new ScriptedInput(),
            new InterpreterOptions { Sound = new RecordingSound() });

        Assert.False(interpreter.Header.Flags2.HasFlag(Flags2.WantsSoundEffects));
    }

    private sealed class RecordingSound : ISound
    {
        public List<int> Bleeps { get; } = [];

        public void Bleep(int number) => Bleeps.Add(number);
    }
}
