// Ported from Inform 7, inflections module: Chapter 3/Linguistic Constants.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Inflections;

/// <summary>
/// Linguistic constants (upstream's <c>Lcon::</c>): genders, persons, numbers, voices,
/// senses, cases and tenses, and the packed references (<c>lcon_ti</c>, an <c>int</c>)
/// which hold an ID together with any combination of them.
/// </summary>
public static class Lcon
{
    public const int NoKnownGenders = 3;
    public const int NeuterGender = 1;
    public const int MasculineGender = 2;
    public const int FeminineGender = 3;

    public const int NoKnownPersons = 3;
    public const int FirstPerson = 0;
    public const int SecondPerson = 1;
    public const int ThirdPerson = 2;

    public const int NoKnownNumbers = 2;
    public const int SingularNumber = 0;
    public const int PluralNumber = 1;

    public const int NoKnownVoices = 2;
    public const int ActiveVoice = 0;
    public const int PassiveVoice = 1;

    public const int NoKnownSenses = 2;
    public const int PositiveSense = 0;
    public const int NegativeSense = 1;

    public const int MaxGrammaticalCases = 25;
    public const int NominativeCase = 0;
    public const int AccusativeCase = 1;

    public const int NoKnownTenses = 7;
    public const int IsTense = 0;
    public const int WasTense = 1;
    public const int HasbeenTense = 2;
    public const int HadbeenTense = 3;
    public const int WillbeTense = 4;
    public const int Custom1Tense = 5;
    public const int Custom2Tense = 6;

    public const int GenderLcbase = 0x00000001;
    public const int GenderLcmask = 0x00000003;
    public const int PersonLcbase = 0x00000004;
    public const int PersonLcmask = 0x0000000C;
    public const int NumberLcbase = 0x00000010;
    public const int NumberLcmask = 0x00000010;
    public const int VoiceLcbase = 0x00000020;
    public const int VoiceLcmask = 0x00000020;
    public const int CaseLcbase = 0x00000040;
    public const int CaseLcmask = 0x000007C0;
    public const int TenseLcbase = 0x00000800;
    public const int TenseLcmask = 0x00003800;
    public const int SenseLcbase = 0x00004000;
    public const int SenseLcmask = 0x00004000;
    public const int IdLcbase = 0x00008000;
    public const int IdLcunmask = 0x00007FFF;

    /// <summary>The axes, as bits which can be summed into a set of them.</summary>
    public const int GenderLcw = 1;
    public const int PersonLcw = 2;
    public const int NumberLcw = 4;
    public const int VoiceLcw = 8;
    public const int CaseLcw = 16;
    public const int TenseLcw = 32;
    public const int SenseLcw = 64;

    public const int MaxLconSetSize =
        NoKnownGenders * NoKnownPersons * NoKnownNumbers * NoKnownVoices *
        NoKnownSenses * MaxGrammaticalCases * NoKnownTenses;

    public static int Base() => 0;
    public static int OfId(int id) => unchecked(id * IdLcbase);

    public static int GetId(int l) => l / IdLcbase;
    public static int GetGender(int l) => (l & GenderLcmask) / GenderLcbase;
    public static int GetPerson(int l) => (l & PersonLcmask) / PersonLcbase;
    public static int GetNumber(int l) => (l & NumberLcmask) / NumberLcbase;
    public static int GetVoice(int l) => (l & VoiceLcmask) / VoiceLcbase;
    public static int GetCase(int l) => (l & CaseLcmask) / CaseLcbase;
    public static int GetTense(int l) => (l & TenseLcmask) / TenseLcbase;
    public static int GetSense(int l) => (l & SenseLcmask) / SenseLcbase;

    public static int SetId(int l, int id) => unchecked((l & IdLcunmask) + id * IdLcbase);
    public static int SetGender(int l, int x) => unchecked((l & ~GenderLcmask) + x * GenderLcbase);
    public static int SetPerson(int l, int x) => unchecked((l & ~PersonLcmask) + x * PersonLcbase);
    public static int SetNumber(int l, int x) => unchecked((l & ~NumberLcmask) + x * NumberLcbase);
    public static int SetVoice(int l, int x) => unchecked((l & ~VoiceLcmask) + x * VoiceLcbase);
    public static int SetCase(int l, int x) => unchecked((l & ~CaseLcmask) + x * CaseLcbase);
    public static int SetTense(int l, int x) => unchecked((l & ~TenseLcmask) + x * TenseLcbase);
    public static int SetSense(int l, int x) => unchecked((l & ~SenseLcmask) + x * SenseLcbase);

    public static void WritePerson(FoundationModule f, TextStream? output, int p)
    {
        switch (p)
        {
            case FirstPerson: f.WriteTo(output, "1p"); break;
            case SecondPerson: f.WriteTo(output, "2p"); break;
            case ThirdPerson: f.WriteTo(output, "3p"); break;
        }
    }

    public static void WriteNumber(FoundationModule f, TextStream? output, int n)
    {
        switch (n)
        {
            case SingularNumber: f.WriteTo(output, "s"); break;
            case PluralNumber: f.WriteTo(output, "p"); break;
        }
    }

    public static void WriteGender(FoundationModule f, TextStream? output, int g)
    {
        switch (g)
        {
            case NeuterGender: f.WriteTo(output, "n"); break;
            case MasculineGender: f.WriteTo(output, "m"); break;
            case FeminineGender: f.WriteTo(output, "f"); break;
        }
    }

    public static void WriteSense(FoundationModule f, TextStream? output, int s)
    {
        if (s == NegativeSense) f.WriteTo(output, "-ve");
        if (s == PositiveSense) f.WriteTo(output, "+ve");
    }

    public static void WriteVoice(FoundationModule f, TextStream? output, int m)
    {
        if (m == ActiveVoice) f.WriteTo(output, "act");
        if (m == PassiveVoice) f.WriteTo(output, "pass");
    }

    public static void WriteTense(FoundationModule f, TextStream? output, int t)
    {
        switch (t)
        {
            case IsTense: f.WriteTo(output, "IS_TENSE"); break;
            case WasTense: f.WriteTo(output, "WAS_TENSE"); break;
            case HasbeenTense: f.WriteTo(output, "HASBEEN_TENSE"); break;
            case HadbeenTense: f.WriteTo(output, "HADBEEN_TENSE"); break;
            case WillbeTense: f.WriteTo(output, "WILLBE_TENSE"); break;
            case Custom1Tense: f.WriteTo(output, "CUSTOM1_TENSE"); break;
            case Custom2Tense: f.WriteTo(output, "CUSTOM2_TENSE"); break;
            default: f.WriteTo(output, "<invalid-tense>"); break;
        }
    }

    public static void WriteCase(FoundationModule f, TextStream? output, int c)
    {
        switch (c)
        {
            case NominativeCase: f.WriteTo(output, "nom"); break;
            case AccusativeCase: f.WriteTo(output, "acc"); break;
            default: f.WriteTo(output, "case%d", c); break;
        }
    }

    public static bool SameButForGender(int a, int b) => a - (a & GenderLcmask) == b - (b & GenderLcmask);
    public static bool SameButForPerson(int a, int b) => a - (a & PersonLcmask) == b - (b & PersonLcmask);
    public static bool SameButForNumber(int a, int b) => a - (a & NumberLcmask) == b - (b & NumberLcmask);
    public static bool SameButForVoice(int a, int b) => a - (a & VoiceLcmask) == b - (b & VoiceLcmask);
    public static bool SameButForCase(int a, int b) => a - (a & CaseLcmask) == b - (b & CaseLcmask);
    public static bool SameButForTense(int a, int b) => a - (a & TenseLcmask) == b - (b & TenseLcmask);
    public static bool SameButForSense(int a, int b) => a - (a & SenseLcmask) == b - (b & SenseLcmask);

    /// <summary>Writes the values of <paramref name="l"/> on the axes in the set <paramref name="desiderata"/>, each after a space.</summary>
    public static void Write(FoundationModule f, TextStream? output, int l, int desiderata)
    {
        for (var axis = 1; axis < 128; axis *= 2)
            if ((desiderata & axis) != 0)
            {
                f.WriteTo(output, " ");
                WriteValueOnAxis(f, output, axis, GetValueOnAxis(axis, l));
            }
    }

    /// <summary>Writes a value on one axis, which must be a single <c>*Lcw</c> bit.</summary>
    public static void WriteValueOnAxis(FoundationModule f, TextStream? output, int axis, int v)
    {
        switch (axis)
        {
            case GenderLcw: WriteGender(f, output, v); break;
            case PersonLcw: WritePerson(f, output, v); break;
            case NumberLcw: WriteNumber(f, output, v); break;
            case VoiceLcw: WriteVoice(f, output, v); break;
            case CaseLcw: WriteCase(f, output, v); break;
            case TenseLcw: WriteTense(f, output, v); break;
            case SenseLcw: WriteSense(f, output, v); break;
            default: InternalErrorException.Raise("bad axis", "services/inflections-module/Chapter 3/Linguistic Constants.w", 262); break;
        }
    }

    public static int GetValueOnAxis(int axis, int a) => axis switch
    {
        GenderLcw => GetGender(a),
        PersonLcw => GetPerson(a),
        NumberLcw => GetNumber(a),
        VoiceLcw => GetVoice(a),
        CaseLcw => GetCase(a),
        TenseLcw => GetTense(a),
        SenseLcw => GetSense(a),
        _ => InternalErrorException.Raise<int>("bad axis", "services/inflections-module/Chapter 3/Linguistic Constants.w", 275),
    };

    public static bool SameButForValueOnAxis(int axis, int a, int b) => axis switch
    {
        GenderLcw => SameButForGender(a, b),
        PersonLcw => SameButForPerson(a, b),
        NumberLcw => SameButForNumber(a, b),
        VoiceLcw => SameButForVoice(a, b),
        CaseLcw => SameButForCase(a, b),
        TenseLcw => SameButForTense(a, b),
        SenseLcw => SameButForSense(a, b),
        _ => InternalErrorException.Raise<bool>("bad axis", "services/inflections-module/Chapter 3/Linguistic Constants.w", 289),
    };

    /// <summary>
    /// Writes the attributes of a set of constants tidily, grouping them into cuboids:
    /// <c>1p s + 1p p + 2p s + 2p p</c> becomes <c>1p/2p s/p</c>. As upstream, this
    /// aims for an adequate answer rather than an optimal one.
    /// </summary>
    public static void WriteSet(FoundationModule f, TextStream? output, int[] set, int setSize, int desiderata)
    {
        if (setSize > MaxLconSetSize) InternalErrorException.Raise("lcon set too large", "services/inflections-module/Chapter 3/Linguistic Constants.w", 332);
        var cuboidNumber = new int[setSize];
        for (var i = 0; i < setSize; i++) cuboidNumber[i] = -1;
        for (int i = 0, cuboid = 0; i < setSize; i++)
            if (cuboidNumber[i] == -1)
            {
                if (cuboid++ > 0) f.WriteTo(output, " +");

                // Find the most volumetric cuboid containing this form.
                cuboidNumber[i] = cuboid;
                var elongatedSides = 0;

                // Repeatedly elongate in the axis which maximises the volume growth.
                int maxElongation;
                do
                {
                    var bestD = 0;
                    maxElongation = 0;
                    var enlarged = new int[setSize];
                    for (var d = 1; d < 128; d *= 2)
                        if ((d & desiderata) != 0)
                        {
                            var elongation = Enlarge(set, setSize, cuboidNumber, enlarged, i, cuboid, d);
                            if (maxElongation < elongation) { maxElongation = elongation; bestD = d; }
                        }
                    if (bestD != 0)
                    {
                        elongatedSides |= bestD;
                        Enlarge(set, setSize, cuboidNumber, enlarged, i, cuboid, bestD);
                        for (var j = 0; j < setSize; j++) cuboidNumber[j] = enlarged[j];
                    }
                } while (maxElongation > 0);

                // Write the resulting cuboid out.
                var unelongatedSides = desiderata;
                for (var d = 1; d < 128; d *= 2)
                {
                    if ((elongatedSides & d) != 0)
                    {
                        unelongatedSides -= d;
                        f.WriteTo(output, " ");
                        var values = new int[setSize];
                        for (int j = 0, vc = 0, terms = 0; j < setSize; j++)
                            if (cuboidNumber[j] == cuboid)
                            {
                                var v = GetValueOnAxis(d, set[j]);
                                var alreadyListed = false;
                                for (var x = 0; x < vc; x++) if (v == values[x]) alreadyListed = true;
                                if (!alreadyListed)
                                {
                                    if (terms++ > 0) f.WriteTo(output, "/");
                                    WriteValueOnAxis(f, output, d, v);
                                    values[vc++] = v;
                                }
                            }
                    }
                }
                Write(f, output, set[i], unelongatedSides);
            }
    }

    /// <summary>Tries to enlarge the cuboid containing item <paramref name="i"/> in axis direction <paramref name="d"/>.</summary>
    private static int Enlarge(int[] set, int setSize, int[] cuboidNumber, int[] enlarged, int i, int cuboid, int d)
    {
        var elongation = 0;
        for (var j = 0; j < setSize; j++) enlarged[j] = cuboidNumber[j];
        var variations = new int[setSize];
        var noVars = 0;

        // Find all the variations on axis d from position i.
        for (var j = 0; j < setSize; j++)
            if (cuboidNumber[j] < 0 || j == i)
            {
                int a = set[i], b = set[j];
                if (SameButForValueOnAxis(d, a, b))
                    variations[noVars++] = GetValueOnAxis(d, b);
            }

        // Check every position has the same variations, and elongate by them.
        var allow = true;
        for (var k = 0; k < setSize; k++)
            if (cuboidNumber[k] == cuboid)
            {
                for (var vc = 0; vc < noVars; vc++)
                {
                    var v = variations[vc];
                    var found = false;
                    for (var j = 0; j < setSize; j++)
                        if (cuboidNumber[j] < 0 || j == k)
                        {
                            int a = set[k], b = set[j];
                            if (SameButForValueOnAxis(d, a, b) && v == GetValueOnAxis(d, b))
                            {
                                if (enlarged[j] == -1)
                                {
                                    enlarged[j] = cuboid;
                                    elongation++;
                                }
                                found = true;
                            }
                        }
                    if (!found) allow = false;
                }
            }
        if (!allow) elongation = 0;
        return elongation;
    }
}
