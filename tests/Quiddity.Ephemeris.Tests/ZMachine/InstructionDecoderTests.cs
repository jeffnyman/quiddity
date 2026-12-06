// Derived from Rezrov: tests/Rezrov.Tests/InstructionDecoderTests.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

using Quiddity.Ephemeris.ZMachine;
using Quiddity.Ephemeris.ZMachine.Instructions;
using Quiddity.Ephemeris.ZMachine.Text;

namespace Quiddity.Ephemeris.Tests.ZMachine;

public class InstructionDecoderTests
{
    private const int Code = 0x400;

    // [zm 14.1] Section 14 has 120 names across every version (119
    // rows, with four numbers that change meaning carrying two names).
    // Version 5 lacks the 18 opcodes only Version 6 has, EXT:5 to 8 and
    // EXT:16 to 29, and the three names it retired: call, sread, and pop.
    private static readonly int NamesInVersion5Count = 120 - 18 - 3;

    /// <summary>
    /// A story file with the given bytes placed at $400, ready to decode.
    /// </summary>
    private static (InstructionDecoder Decoder, ZMemory Memory) Decoder(ZMachineVersion version, params byte[] code)
    {
        var bytes = new byte[2048];
        bytes[0x00] = (byte)version;
        bytes[0x05] = 0x40;
        bytes[0x0F] = 0x40;
        code.CopyTo(bytes, Code);

        var memory = new ZMemory(bytes);
        var header = new StoryHeader(memory);
        return (new InstructionDecoder(memory, new ZTextDecoder(memory, header)), memory);
    }

    private static Instruction Decode(ZMachineVersion version, params byte[] code) =>
        Decoder(version, code).Decoder.Decode(Code);

    [Fact]
    public void DecodesTheStandardsIncChkExample()
    {
        // [zm 4] The first worked example: @inc_chk c 0 label as
        // 05 02 00 d4. Long form, 2OP, opcode 5, two small constants, and
        // a one-byte branch on true with offset 20.
        var instruction = Decode(ZMachineVersion.V5, 0x05, 0x02, 0x00, 0xD4);

        Assert.Equal(InstructionForm.LongForm, instruction.Form);
        Assert.Equal(OperandCount.TwoOp, instruction.OperandCount);
        Assert.Equal(5, instruction.OpcodeNumber);
        Assert.Equal(Opcode.IncChk, instruction.Opcode);
        Assert.Equal(
            [new Operand(OperandType.SmallConstant, 2), new Operand(OperandType.SmallConstant, 0)],
            instruction.Operands);

        var branch = Assert.NotNull(instruction.Branch);
        Assert.True(branch.OnTrue);
        Assert.Equal(20, branch.Offset);
        Assert.Equal(Code + 4, instruction.NextAddress);

        // [zm 4.7.2] "Since label is 18 bytes forward from here" means
        // from the byte after the branch data.
        Assert.Equal(instruction.NextAddress + 18, branch.Target(instruction.NextAddress));
        Assert.Equal("inc_chk #02 #00 ?20", instruction.ToString());
    }

    [Fact]
    public void DecodesTheStandardsPrintExample()
    {
        // [zm 4] @print "Hello.^" as b2 11 aa 46 34 16 45 9c a5: short
        // form, 0OP, opcode 2, then four words of text ending with the one
        // whose top bit is set.
        var instruction = Decode(ZMachineVersion.V5, 0xB2, 0x11, 0xAA, 0x46, 0x34, 0x16, 0x45, 0x9C, 0xA5);

        Assert.Equal(InstructionForm.ShortForm, instruction.Form);
        Assert.Equal(OperandCount.ZeroOp, instruction.OperandCount);
        Assert.Equal(Opcode.Print, instruction.Opcode);
        Assert.Empty(instruction.Operands);
        Assert.Equal(Code + 1, instruction.TextAddress);

        // [zm 4.8] Execution continues after the last word of the text.
        Assert.Equal(Code + 9, instruction.NextAddress);
        Assert.Equal(9, instruction.Length);
    }

    [Fact]
    public void DecodesTheStandardsMulExample()
    {
        // [zm 4] @mul 1000 c -> sp as d6 2f 03 e8 02 00: variable form,
        // 2OP, opcode 22, types byte giving a large constant and a
        // variable, then the store to the stack.
        var instruction = Decode(ZMachineVersion.V5, 0xD6, 0x2F, 0x03, 0xE8, 0x02, 0x00);

        Assert.Equal(InstructionForm.VariableForm, instruction.Form);
        Assert.Equal(OperandCount.TwoOp, instruction.OperandCount);
        Assert.Equal(22, instruction.OpcodeNumber);
        Assert.Equal(Opcode.Mul, instruction.Opcode);
        Assert.Equal(
            [new Operand(OperandType.LargeConstant, 1000), new Operand(OperandType.Variable, 2)],
            instruction.Operands);
        Assert.Equal((byte)0, instruction.StoreVariable);
        Assert.Null(instruction.Branch);
        Assert.Equal(Code + 6, instruction.NextAddress);
        Assert.Equal("mul #03E8 L01 -> sp", instruction.ToString());
    }

    [Fact]
    public void DecodesTheStandardsCall1nExample()
    {
        // [zm 4] @call_1n Message as 8f 01 56: short form, 1OP, opcode
        // 15, one large constant. call_1n exists from Version 5.
        var instruction = Decode(ZMachineVersion.V5, 0x8F, 0x01, 0x56);

        Assert.Equal(InstructionForm.ShortForm, instruction.Form);
        Assert.Equal(OperandCount.OneOp, instruction.OperandCount);
        Assert.Equal(15, instruction.OpcodeNumber);
        Assert.Equal(Opcode.Call1n, instruction.Opcode);
        Assert.Equal([new Operand(OperandType.LargeConstant, 0x0156)], instruction.Operands);
        Assert.Null(instruction.StoreVariable);
        Assert.Equal(Code + 3, instruction.NextAddress);
    }

    [Fact]
    public void DecodesExtendedForm()
    {
        // [zm 4.3.4] $BE, then the opcode number, then a types byte. Two
        // small constants for log_shift, and a store.
        var instruction = Decode(ZMachineVersion.V5, 0xBE, 0x02, 0x5F, 0x10, 0x03, 0x00);

        Assert.Equal(InstructionForm.ExtendedForm, instruction.Form);
        Assert.Equal(OperandCount.Var, instruction.OperandCount);
        Assert.Equal(2, instruction.OpcodeNumber);
        Assert.Equal(Opcode.LogShift, instruction.Opcode);
        Assert.Equal(2, instruction.Operands.Count);
        Assert.Equal((byte)0, instruction.StoreVariable);
        Assert.Equal(Code + 6, instruction.NextAddress);
    }

    [Fact]
    public void AVariableForm2OpCanHaveFourOperands()
    {
        // [zm 4.4.3] $C1 is variable form with bit 5 clear, so 2OP:1, je,
        // and the types byte $55 gives four small constants.
        var instruction = Decode(ZMachineVersion.V5, 0xC1, 0x55, 0x01, 0x02, 0x03, 0x04, 0xC2);

        Assert.Equal(OperandCount.TwoOp, instruction.OperandCount);
        Assert.Equal(Opcode.Je, instruction.Opcode);
        Assert.Equal(4, instruction.Operands.Count);
        Assert.Equal(new Branch(true, 2), instruction.Branch);
        Assert.Equal(Code + 7, instruction.NextAddress);
    }

    [Fact]
    public void OmittedTypesEndTheOperandList()
    {
        // [zm 4.4.3] The standard's example: $$00101111 is a large
        // constant, a variable, and nothing more.
        var instruction = Decode(ZMachineVersion.V5, 0xE0, 0x2F, 0x12, 0x34, 0x05, 0x00);

        Assert.Equal(Opcode.CallVs, instruction.Opcode);
        Assert.Equal(
            [new Operand(OperandType.LargeConstant, 0x1234), new Operand(OperandType.Variable, 5)],
            instruction.Operands);

        // And $$11111111 is a VAR instruction with no operands at all.
        var bare = Decode(ZMachineVersion.V5, 0xE0, 0xFF, 0x00);
        Assert.Empty(bare.Operands);
        Assert.Equal(Code + 3, bare.NextAddress);
    }

    [Fact]
    public void CallVs2TakesASecondTypesByte()
    {
        // [zm 4.4.3.1] VAR:12 reads two types bytes: here a large constant
        // and three variables, then two more large constants, six
        // operands in all, followed by the store.
        var instruction = Decode(
            ZMachineVersion.V5,
            0xEC, 0x2A, 0x0F,
            0x12, 0x34, 0x01, 0x02, 0x03, 0x00, 0x10, 0x00, 0x20,
            0x00);

        Assert.Equal(Opcode.CallVs2, instruction.Opcode);
        Assert.Equal(6, instruction.Operands.Count);
        Assert.Equal(new Operand(OperandType.LargeConstant, 0x0020), instruction.Operands[5]);
        Assert.Equal((byte)0, instruction.StoreVariable);
        Assert.Equal(Code + 13, instruction.NextAddress);
    }

    [Fact]
    public void ALongBranchIsASigned14BitOffset()
    {
        // [zm 4.7] Bit 6 clear means two bytes. Here jz with branch on
        // false and an offset of -3, which is $3FFD in 14 bits.
        var instruction = Decode(ZMachineVersion.V5, 0x90, 0x05, 0x3F, 0xFD);

        var branch = Assert.NotNull(instruction.Branch);
        Assert.False(branch.OnTrue);
        Assert.Equal(-3, branch.Offset);
        Assert.Equal(Code + 4, instruction.NextAddress);

        // [zm 4.7.2] Backward, past the whole instruction and one more.
        Assert.Equal(Code - 1, branch.Target(instruction.NextAddress));
        Assert.Equal("jz #05 ?~-3", instruction.ToString());

        // A positive long offset, 300, for good measure.
        var forward = Decode(ZMachineVersion.V5, 0x90, 0x05, 0x81, 0x2C);
        Assert.Equal(300, Assert.NotNull(forward.Branch).Offset);
    }

    [Fact]
    public void BranchOffsetsZeroAndOneReturnFromTheRoutine()
    {
        // [zm 4.7.1]
        var returnsFalse = Assert.NotNull(Decode(ZMachineVersion.V5, 0x90, 0x05, 0xC0).Branch);
        Assert.True(returnsFalse.ReturnsFalse);
        Assert.Equal("?rfalse", returnsFalse.ToString());

        var returnsTrue = Assert.NotNull(Decode(ZMachineVersion.V5, 0x90, 0x05, 0x41).Branch);
        Assert.True(returnsTrue.ReturnsTrue);
        Assert.False(returnsTrue.OnTrue);
        Assert.Equal("?~rtrue", returnsTrue.ToString());
    }

    [Fact]
    public void AnOpcodeCanBothStoreAndBranch()
    {
        // [zm 14] get_child is marked in both columns: the store byte
        // comes first, then the branch.
        var instruction = Decode(ZMachineVersion.V5, 0xA2, 0x05, 0x00, 0xC5);

        Assert.Equal(Opcode.GetChild, instruction.Opcode);
        Assert.Equal([new Operand(OperandType.Variable, 5)], instruction.Operands);
        Assert.Equal((byte)0, instruction.StoreVariable);
        Assert.Equal(new Branch(true, 5), instruction.Branch);
        Assert.Equal("get_child L04 -> sp ?5", instruction.ToString());
    }

    [Fact]
    public void SaveAndRestoreAreExtendedOpcodesThatStore()
    {
        // [zm 14] 0OP:181 and 0OP:182 do not exist from Version 5, where
        // save and restore are EXT:0 and EXT:1 and store their result.
        Assert.Throws<InvalidDataException>(() => Decode(ZMachineVersion.V5, 0xB5, 0x07));
        Assert.Throws<InvalidDataException>(() => Decode(ZMachineVersion.V5, 0xB6, 0x07));

        var save = Decode(ZMachineVersion.V5, 0xBE, 0x00, 0xFF, 0x07);
        Assert.Equal(Opcode.Save, save.Opcode);
        Assert.Equal((byte)7, save.StoreVariable);
        Assert.Null(save.Branch);

        var restore = Decode(ZMachineVersion.V8, 0xBE, 0x01, 0xFF, 0x07);
        Assert.Equal(Opcode.Restore, restore.Opcode);
        Assert.Equal((byte)7, restore.StoreVariable);
    }

    [Fact]
    public void PullNamesItsVariableAsAnOperand()
    {
        // [zm 14] VAR:233 names its variable as an operand outside
        // Version 6, and stores nothing. The types byte $7F is one small
        // constant and three omitted.
        var pull = Decode(ZMachineVersion.V5, 0xE9, 0x7F, 0x01);
        Assert.Equal(Opcode.Pull, pull.Opcode);
        Assert.Single(pull.Operands);
        Assert.Null(pull.StoreVariable);
        Assert.Equal(Code + 3, pull.NextAddress);
    }

    [Fact]
    public void OpcodesTheVersionDoesNotHaveAreIllegal()
    {
        // [zm 14.2] 2OP:0 never existed and 2OP:29 does not either,
        // while call_2s, from Version 4, is there.
        Assert.Throws<InvalidDataException>(() => Decode(ZMachineVersion.V5, 0x00, 0x01, 0x02));
        Assert.Throws<InvalidDataException>(() => Decode(ZMachineVersion.V5, 0x1D, 0x01, 0x02));
        Assert.Equal(Opcode.Call2s, Decode(ZMachineVersion.V5, 0x19, 0x01, 0x02, 0x00).Opcode);
    }

    [Fact]
    public void ExtendedOpcodesFrom30UpAreUnknownRatherThanIllegal()
    {
        // [zm 14.2.1] To be ignored, so they decode, with no store or
        // branch assumed, and can be stepped over.
        var instruction = Decode(ZMachineVersion.V5, 0xBE, 0x1E, 0xFF);

        Assert.Equal(Opcode.Unknown, instruction.Opcode);
        Assert.Equal("ext_30", instruction.Name);
        Assert.Empty(instruction.Operands);
        Assert.Equal(Code + 3, instruction.NextAddress);
    }

    [Fact]
    public void Version6OpcodesAreNotInVersion5()
    {
        // [zm 14] draw_picture is EXT:5 and set_margins EXT:8, Version 6
        // only, as are EXT:16 to 29; save_undo is EXT:9 in any version
        // from 5.
        Assert.Throws<InvalidDataException>(() => Decode(ZMachineVersion.V5, 0xBE, 0x05, 0xFF));
        Assert.Throws<InvalidDataException>(() => Decode(ZMachineVersion.V8, 0xBE, 0x08, 0xFF));
        Assert.Throws<InvalidDataException>(() => Decode(ZMachineVersion.V5, 0xBE, 0x10, 0xFF));
        Assert.Throws<InvalidDataException>(() => Decode(ZMachineVersion.V5, 0xBE, 0x1D, 0xFF));
        Assert.Equal(Opcode.SaveUndo, Decode(ZMachineVersion.V5, 0xBE, 0x09, 0xFF, 0x00).Opcode);
    }

    [Fact]
    public void TheOpcodeTableCoversEveryRowOfSection14ThatVersion5Has()
    {
        // [zm 14.1] Counting distinct names across every count and
        // number, less the ones the standard ignores rather than
        // defines. save and restore are counted once, as EXT:0 and 1.
        var names = new HashSet<string>();

        for (var number = 0; number < 32; number++)
        {
            Add(OpcodeTable.Resolve(InstructionForm.LongForm, OperandCount.TwoOp, number));
            Add(OpcodeTable.Resolve(InstructionForm.VariableForm, OperandCount.Var, number));
        }

        for (var number = 0; number < 16; number++)
        {
            Add(OpcodeTable.Resolve(InstructionForm.ShortForm, OperandCount.OneOp, number));
            Add(OpcodeTable.Resolve(InstructionForm.ShortForm, OperandCount.ZeroOp, number));
        }

        for (var number = 0; number < 30; number++)
        {
            Add(OpcodeTable.Resolve(InstructionForm.ExtendedForm, OperandCount.Var, number));
        }

        Assert.Equal(NamesInVersion5Count, names.Count);
        Assert.DoesNotContain("draw_picture", names);
        Assert.DoesNotContain("sread", names);
        Assert.Contains("aread", names);
        Assert.Contains("call_vs", names);
        Assert.Contains("save_undo", names);

        void Add(OpcodeInfo? info)
        {
            if (info is not null)
            {
                names.Add(info.Name);
            }
        }
    }

    [Fact]
    public void ReadsRoutineHeaders()
    {
        var (_, memory) = Decoder(ZMachineVersion.V5, 0x02, 0xB0);

        // [zm 5.2] Two locals, and [zm 5.2.1] from Version 5 no initial
        // values, so [zm 5.3] the code follows at once.
        var header = RoutineHeader.Read(memory, Code);
        Assert.Equal(2, header.LocalCount);
        Assert.Equal(Code + 1, header.CodeAddress);

        // [zm 5.2] At most 15.
        var (_, bad) = Decoder(ZMachineVersion.V5, 0x10);
        Assert.Throws<InvalidDataException>(() => RoutineHeader.Read(bad, Code));
    }
}
