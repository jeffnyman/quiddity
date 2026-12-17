// Derived from Rezrov: tests/Rezrov.Tests/ZTextEncoderTests.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

using Quiddity.Ephemeris.ZMachine;
using Quiddity.Ephemeris.ZMachine.Text;

namespace Quiddity.Ephemeris.Tests.ZMachine;

public class ZTextEncoderTests
{
    private static ZTextEncoder Encoder() => new(AlphabetTable.Default);

    private static byte[] Encode(string word) => Encoder().EncodeWord(word);

    [Fact]
    public void EncodesTheStandardsWorkedExample()
    {
        // [zm 3.7] The example: "i" is Z-character 14 followed by eight
        // 5s. The standard prints the first word as $48a5, and the
        // editor's note shows that is a long-standing misprint: packing
        // 14, 5, 5 gives $38a5. The other two words are as printed.
        Assert.Equal(new byte[] { 0x38, 0xA5, 0x14, 0xA5, 0x94, 0xA5 }, Encode("i"));
    }

    [Fact]
    public void TheEncodedSizeIsNineZCharactersInSixBytes()
    {
        // [zm 13.4]
        Assert.Equal(9, Encoder().ZCharacterCount);
        Assert.Equal(6, Encoder().EncodedLength);
        Assert.Equal(6, Encoder().EncodeWord("x").Length);
    }

    [Fact]
    public void Version3EncodesSixZCharactersInFourBytes()
    {
        // [zm 13.3]
        var encoder = new ZTextEncoder(AlphabetTable.Default, ZMachineVersion.V3);
        Assert.Equal(6, encoder.ZCharacterCount);
        Assert.Equal(4, encoder.EncodedLength);

        // "lantern" and "lanter" are the same word to a Version 3 game.
        Assert.Equal(encoder.EncodeWord("lanter"), encoder.EncodeWord("lantern"));
        Assert.Equal(4, encoder.EncodeWord("x").Length);
    }

    [Fact]
    public void EncodesLowerCaseLettersWithoutShifts()
    {
        // 'h','e','l','l','o' are 13,10,17,17,20, then four pads.
        Assert.Equal(ZChars.Words(13, 10, 17, 17, 20, 5, 5, 5, 5), Encode("hello"));
    }

    [Fact]
    public void EncodesCharactersOutsideEveryAlphabetWithTheEscape()
    {
        // [zm 3.4] '@' is ZSCII 64: shift to A2, escape, 2, 0.
        Assert.Equal(ZChars.Words(5, 6, 2, 0, 5, 5, 5, 5, 5), Encode("@"));
    }

    [Fact]
    public void EncodesUpperCaseAndPunctuationWithSingleShifts()
    {
        // [zm 3.2.3] 4 for one character in A1, 5 for one in A2. The
        // encoder does not lower-case, so a capital costs a shift and a
        // digit, which is only in A2, costs another.
        Assert.Equal(ZChars.Words(4, 6, 5, 8, 6, 5, 5, 5, 5), Encode("A0a"));
    }

    [Fact]
    public void CutsOffAtTheFixedLengthLeavingConstructionsIncomplete()
    {
        // [zm 3.7] "abcdef@" is 6 letters and a 4 Z-character escape,
        // one too many. The escape is left incomplete rather than
        // dropped: a to f, 5, 6, 2 and no room for the 0.
        Assert.Equal(ZChars.Words(6, 7, 8, 9, 10, 11, 5, 6, 2), Encode("abcdef@"));

        // Nine letters fit exactly and the tenth is lost.
        Assert.Equal(ZChars.Words(6, 7, 8, 9, 10, 11, 12, 13, 14), Encode("abcdefghij"));
    }

    [Fact]
    public void PadsWithFives()
    {
        // [zm 3.7] The pad character, if needed, must be 5.
        Assert.Equal(ZChars.Words(6, 5, 5, 5, 5, 5, 5, 5, 5), Encode("a"));
        Assert.Equal(ZChars.Words(5, 5, 5, 5, 5, 5, 5, 5, 5), Encode(""));
    }

    [Fact]
    public void UsesTheStorysOwnAlphabetTable()
    {
        // A Version 5 table where 'x' is the first letter of A0 and 'q'
        // is the first usable slot of A2.
        var table = new byte[AlphabetTable.LengthInBytes];
        Array.Fill(table, (byte)'x', 0, 26);
        Array.Fill(table, (byte)'y', 26, 26);
        Array.Fill(table, (byte)'q', 52, 26);

        var memory = new ZMemory(new byte[256]);
        for (var i = 0; i < table.Length; i++)
        {
            memory.WriteByte(64 + i, table[i]);
        }

        var encoder = new ZTextEncoder(AlphabetTable.Read(memory, 64));

        // 'x' is Z-character 6 in A0. 'q' is found at Z-character 8 of A2,
        // since 6 is the escape and 7 was overwritten with the newline.
        Assert.Equal(ZChars.Words(6, 5, 8, 5, 5, 5, 5, 5, 5), encoder.EncodeWord("xq"));

        // 'a' is in no alphabet at all now, so it takes the escape.
        Assert.Equal(ZChars.Words(5, 6, 'a' >> 5, 'a' & 31, 5, 5, 5, 5, 5), encoder.EncodeWord("a"));
    }

    [Fact]
    public void RejectsNonAsciiStrings()
    {
        Assert.Throws<ArgumentException>(() => Encode("ä"));
    }

    [Fact]
    public void EncodesExtraCharactersGivenAsZscii()
    {
        // ZSCII 155 is a-diaeresis in the default table, which is in no
        // alphabet, so it is escaped: 155 >> 5 is 4 and 155 & 31 is 27.
        Assert.Equal(
            ZChars.Words(5, 6, 4, 27, 5, 5, 5, 5, 5),
            Encoder().EncodeWord(new byte[] { 155 }));
    }
}
