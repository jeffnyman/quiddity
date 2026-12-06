// Derived from Rezrov: tests/Rezrov.Tests/InterpreterNumberTests.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

using Quiddity.Ephemeris.ZMachine;
using Quiddity.Ephemeris.ZMachine.Execution;

namespace Quiddity.Ephemeris.Tests.ZMachine;

public partial class InterpreterTests
{
    [Fact]
    public void TheChosenMachineGoesIntoTheHeader()
    {
        var run = Execute(new Assembler().Quit(), options: new InterpreterOptions { InterpreterNumber = InterpreterNumber.Macintosh });

        // [zm 11.1.3] The number the game reads is the one asked for.
        Assert.Equal(InterpreterNumber.Macintosh, run.Interpreter.Header.InterpreterNumber);
        Assert.Equal(InterpreterNumber.Macintosh, run.Interpreter.InterpreterNumber);
    }

    [Fact]
    public void TheMachineIsAnIbmPcUnlessToldOtherwise()
    {
        var run = Execute(new Assembler().Quit());

        // [zm 11.1.3] and [zm 11.1.3.1]
        Assert.Equal(InterpreterNumber.IbmPc, run.Interpreter.Header.InterpreterNumber);
        Assert.Equal((byte)'E', run.Interpreter.Header.InterpreterVersion);
    }

    [Fact]
    public void TheVersionLetterAndAnyHeaderFieldCanBeSetByTheHost()
    {
        var run = Execute(
            new Assembler().Quit(),
            options: new InterpreterOptions
            {
                InterpreterVersion = (byte)'F',
                AdjustHeader = header =>
                {
                    header.ScreenHeightLines = 24;
                    header.ScreenWidthCharacters = 70;
                },
            });

        Assert.Equal((byte)'F', run.Interpreter.Header.InterpreterVersion);
        Assert.Equal(24, run.Interpreter.Header.ScreenHeightLines);
        Assert.Equal(70, run.Interpreter.Header.ScreenWidthCharacters);
    }
}
