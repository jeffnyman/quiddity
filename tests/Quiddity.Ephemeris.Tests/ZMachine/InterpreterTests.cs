// Derived from Rezrov: tests/Rezrov.Tests/InterpreterTests.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

using Quiddity.Ephemeris.ZMachine;
using Quiddity.Ephemeris.ZMachine.Execution;
using Quiddity.Ephemeris.ZMachine.Input;
using Quiddity.Ephemeris.ZMachine.Screen;
using Quiddity.Ephemeris.ZMachine.Streams;
using Quiddity.Ephemeris.ZMachine.Text;

namespace Quiddity.Ephemeris.Tests.ZMachine;

public partial class InterpreterTests
{
    private const int Globals = 0x100;
    private const int Objects = 0x200;
    private const int Code = 0x1000;
    private const int RoutineA = 0x1100;
    private const int RoutineB = 0x1200;
    private const int Strings = 0x1300;

    // Variable numbers for the first three globals.
    private const int G0 = 0x10;
    private const int G1 = 0x11;
    private const int G2 = 0x12;

    /// <summary>
    /// A story whose code starts at $1000, with dynamic memory ending at
    /// $400, a globals table at $100, and an object table at $200 holding
    /// a room with a lamp inside it. Routines A and B can be filled in
    /// per test. The dictionary at $380 is empty until a test fills it
    /// with <see cref="Words"/>, and the abbreviation table points at
    /// harmless empty space.
    /// </summary>
    private sealed class Story
    {
        public const int DictionaryAddress = 0x380;

        public byte[] Bytes { get; } = new byte[8192];

        public ZMachineVersion Version { get; }

        public Story(ZMachineVersion version)
        {
            Version = version;
            Bytes[0x00] = (byte)version;
            PutWord(0x04, 0x0400);
            PutWord(0x06, Code);
            PutWord(0x08, DictionaryAddress);
            PutWord(0x0A, Objects);
            PutWord(0x0C, Globals);
            PutWord(0x0E, 0x0400);
            PutWord(0x18, 0x0300);

            // An empty dictionary: no separators, six-byte entries, none.
            Bytes[DictionaryAddress + 1] = 6;

            BuildObjects();
        }

        // [zm 1.2.3] Packed addresses, with zero offsets in the header.
        public ushort Packed(int address) => Version == ZMachineVersion.V8
            ? (ushort)(address / 8)
            : (ushort)(address / 4);

        public void PutWord(int address, int value)
        {
            Bytes[address] = (byte)(value >> 8);
            Bytes[address + 1] = (byte)value;
        }

        public void Put(int address, byte[] data) => data.CopyTo(Bytes, address);

        /// <summary>
        /// Fills the game's dictionary with words, sorted as [zm 13.2]
        /// requires, with comma and period as the word separators.
        /// </summary>
        public void Words(params string[] words) => WriteDictionary(DictionaryAddress, ",."u8.ToArray(), sorted: true, words);

        /// <summary>
        /// Writes a user dictionary for tokenise: no separators, and
        /// [zm op:tokenise] a negative count meaning that many entries,
        /// unsorted, kept in the order given.
        /// </summary>
        public void UserWords(int address, params string[] words) => WriteDictionary(address, [], sorted: false, words);

        private void WriteDictionary(int address, byte[] separators, bool sorted, string[] words)
        {
            var encoder = new ZTextEncoder(AlphabetTable.Default);
            var entries = words.Select(encoder.EncodeWord).ToList();
            if (sorted)
            {
                entries.Sort((a, b) => a.AsSpan().SequenceCompareTo(b));
            }

            // [zm 13.2] Separator count and separators, the entry length,
            // the count, then the entries: the encoded word plus one byte
            // of data each.
            var at = address;
            Bytes[at++] = (byte)separators.Length;
            Put(at, separators);
            at += separators.Length;
            Bytes[at++] = ZTextEncoder.EncodedLength + 1;
            PutWord(at, sorted ? entries.Count : -entries.Count & 0xFFFF);
            at += 2;

            foreach (var entry in entries)
            {
                Put(at, entry);
                at += ZTextEncoder.EncodedLength + 1;
            }
        }

        /// <summary>
        /// Writes a routine: the local count, then the code, since from
        /// Version 5 there are no initial values for the locals.
        /// </summary>
        public void Routine(int address, int locals, byte[] code)
        {
            Bytes[address] = (byte)locals;
            Put(address + 1, code);
        }

        // Object 1 is a room named "room" with attribute 3 set and a
        // property 5 of two bytes and a property 2 of one byte. Object 2
        // is a lamp named "lamp" inside the room.
        private void BuildObjects()
        {
            const int defaults = 63;
            const int entry = 14;
            var first = Objects + (defaults * 2);
            var tables = first + (2 * entry);

            PutWord(Objects + ((5 - 1) * 2), 0x0505);

            WriteObject(first, parent: 0, sibling: 0, child: 2, properties: tables, attribute: 3);
            WriteObject(first + entry, parent: 1, sibling: 0, child: 0, properties: tables + 0x20, attribute: -1);

            var at = tables;
            var name = ZChars.Text("room");
            Bytes[at++] = (byte)(name.Length / 2);
            Put(at, name);
            at += name.Length;

            // [zm 12.4.2.1] Number 5, two bytes long.
            Bytes[at++] = 0x40 | 5;

            PutWord(at, 0x1234);
            at += 2;

            // [zm 12.4.2.2] A one-byte property 2: number 2 with bit 6
            // clear.
            Bytes[at++] = 2;
            Bytes[at++] = 0x77;
            Bytes[at] = 0;

            at = tables + 0x20;
            name = ZChars.Text("lamp");
            Bytes[at++] = (byte)(name.Length / 2);
            Put(at, name);
            at += name.Length;
            Bytes[at] = 0;

            void WriteObject(int address, int parent, int sibling, int child, int properties, int attribute)
            {
                if (attribute >= 0)
                {
                    Bytes[address + (attribute / 8)] |= (byte)(0x80 >> (attribute % 8));
                }

                PutWord(address + 6, parent);
                PutWord(address + 8, sibling);
                PutWord(address + 10, child);
                PutWord(address + 12, properties);
            }
        }
    }

    private sealed class Run
    {
        public Run(Story story, string output, Interpreter interpreter)
        {
            Story = story;
            Output = output;
            Interpreter = interpreter;
        }

        public Story Story { get; }

        public string Output { get; }

        public Interpreter Interpreter { get; }

        public ushort Global(int number) => Interpreter.State.ReadGlobal(number);
    }

    /// <summary>
    /// Runs code placed at the start address until it quits, with a
    /// generous instruction limit so a broken loop fails rather than
    /// hangs.
    /// </summary>
    private static Run Execute(
        Assembler code,
        Action<Story>? setup = null,
        ZMachineVersion version = ZMachineVersion.V5,
        IInput? input = null,
        IScreen? screen = null,
        IFileChooser? files = null,
        Action<Interpreter>? before = null,
        InterpreterOptions? options = null)
    {
        var story = new Story(version);
        story.Put(Code, code.ToArray());
        setup?.Invoke(story);

        var memory = new ZMemory(story.Bytes);
        var writer = new StringWriter();
        options ??= new InterpreterOptions();
        if (files is not null)
        {
            options = new InterpreterOptions
            {
                Random = options.Random,
                Files = files,
                Sound = options.Sound,
                InterpreterNumber = options.InterpreterNumber,
                InterpreterVersion = options.InterpreterVersion,
                ErrorLevel = options.ErrorLevel,
                AdjustHeader = options.AdjustHeader,
            };
        }

        var interpreter = new Interpreter(memory, screen ?? new TextWriterScreen(writer), input ?? new ScriptedInput(), options);
        before?.Invoke(interpreter);

        interpreter.Run(10000);
        Assert.True(interpreter.HasQuit, "The program did not quit within 10000 instructions.");

        return new Run(story, writer.ToString(), interpreter);
    }

    /// <summary>
    /// A machine over the given code, ready at the start address rather
    /// than run, for a test that wants to stop partway through.
    /// </summary>
    private static Interpreter Machine(Assembler code, Action<Story>? setup = null)
    {
        var story = new Story(ZMachineVersion.V5);
        story.Put(Code, code.ToArray());
        setup?.Invoke(story);

        return new Interpreter(
            new ZMemory(story.Bytes),
            new TextWriterScreen(new StringWriter()),
            new ScriptedInput());
    }

    // A branch that skips a three-byte instruction, such as a long-form
    // store of a small constant, needs an offset of 5: [zm 4.7.2] the
    // target is the address after the branch data plus the offset minus 2.
    private const int SkipStore = 5;
}
