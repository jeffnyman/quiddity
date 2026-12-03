// Ported from Inform 7, multimedia module: Chapter 2/Sound Effects.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsK = Quiddity.Kinds.Kinds;

namespace Quiddity.Compiler.Multimedia;

/// <summary>Upstream's <c>sounds_data</c>.</summary>
public sealed class SoundsData : Allocated
{
    public Wording Name;
    public Filename? FilenameOfSoundFile;
    public int SoundNumber;
    public int AltDescription;
    public Instance? AsInstance;
}

public sealed partial class MultimediaModule
{
    public Kind? KSoundName; // K_sound_name
    public int AllowSoundCreations; // allow_sound_creations
}

public sealed partial class MultimediaNonterminals
{
    private const string SoundEffectsW = "inform7/multimedia-module/Chapter 2/Sound Effects.w";

    private int NewSoundSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[2]; xp = rp[2]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int NewSoundSentenceObjectUnarticledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 1; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int NounphraseSoundC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; xp = Diagrams.NewUnparsedNoun(Module!.Linguistics, w); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SoundSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; Alttext = r[2]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SoundSourceC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_SoundNotTextual", SoundEffectsW, 81),
                    "a sound effect can only be declared as a quoted file name",
                    "which should be the name of an AIFF or OGG file inside the Sounds " +
                    "subfolder of the project's .materials folder. For instance, 'Sound " +
                    "of Swordplay is the file \"Crossed Swords.aiff\".'");
                x = 0;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class Sounds
{
    private const string SoundEffectsW = "inform7/multimedia-module/Chapter 2/Sound Effects.w";

    public static void Start(CompilerModule cm)
    {
        PluginCalls.Plug(cm, CoreModule.MakeSpecialMeaningsPlug,
            (Func<CompilerModule, int>)MakeSpecialMeanings);
        PluginCalls.Plug(cm, CoreModule.NewBaseKindNotifyPlug,
            (Func<CompilerModule, Kind?, TextStream?, Wording, int>)NewBaseKindNotify);
        PluginCalls.Plug(cm, CoreModule.NewInstanceNotifyPlug,
            (Func<CompilerModule, Instance?, int>)NewNamedInstanceNotify);
        PluginCalls.Plug(cm, CoreModule.ProductionLinePlug,
            (Func<CompilerModule, int, int, StopwatchTimer?, int>)ProductionLine);
    }

    public static int ProductionLine(CompilerModule cm, int stage, int debugging, StopwatchTimer? sequenceTimer)
    {
        if (stage == CoreModule.Inter1Cseq)
            Sequence.Bench(cm, sequenceTimer, "RTMultimedia__compile_sounds", RTMultimedia.CompileSounds);
        return 0;
    }

    public static int MakeSpecialMeanings(CompilerModule cm)
    {
        BootVerbs.Declare(cm, NewSoundSMF, "new-sound", 2);
        return 0;
    }

    public static int NewSoundSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs)
    {
        var SW = NPs is not null ? NPs[0] : Wordings.EmptyWording;
        var OW = NPs is not null ? NPs[1] : Wordings.EmptyWording;
        var nts = cm.Multimedia.Nonterminals;
        var preform = cm.Words.Preform;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft:
                if ((preform.ParseNtAgainstWordRange(nts.NounphraseSound, SW) != 0) &&
                    (preform.ParseNtAgainstWordRange(nts.NewSoundSentenceObject, OW) != 0))
                {
                    var O = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpUnparsed, SW);
                    V!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    V.Next!.Next = O;
                    return 1;
                }
                break;
            case AssertionsModule.Pass1Smft:
                RegisterSound(cm, Node.GetText(V!.Next), Node.GetText(V.Next!.Next));
                break;
        }
        return 0;
    }

    public static void RegisterSound(CompilerModule cm, Wording W, Wording FN)
    {
        var nts = cm.Multimedia.Nonterminals;
        nts.Alttext = -1;
        if (cm.Words.Preform.ParseNtAgainstWordRange(nts.SoundSentenceObject, FN) != 0)
        {
            var wn = cm.Words.Nonterminals.MostRecentResult;
            if (wn > 0) cm.Words.Word.Dequote(wn);
            if (nts.Alttext > 0) cm.Words.Word.Dequote(nts.Alttext);
            // Vet the sound name for safety
            AssertionsCreator.VetNameForNoun(cm, W);
            if ((cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SValue, W) != 0) &&
                (Rvalues.IsCONSTANTOfKind(cm, (ParseNode?)cm.Words.Nonterminals.MostRecentResultP,
                    cm.Multimedia.KSoundName) != 0))
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_SoundDuplicate", SoundEffectsW, 122),
                    "this is already the name of a sound effect",
                    "so there must be some duplication somewhere.");
                return;
            }
            var id = Task.GetNextFreeBlorbResourceID(cm);
            var leaf = Str.New();
            cm.Foundation.WriteTo(leaf, "%N", wn);
            if (Str.IsWhitespace(leaf))
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_SoundWhiteSpace", SoundEffectsW, 103),
                    "this is not a filename I can use",
                    "because it is either empty or contains only spaces.");
                return;
            }
            var soundFile = ResourceFinder.FindResource(cm, Task.SoundsDepartment(cm), leaf, FN);
            if (soundFile is not null)
            {
                SoundsCreate(cm, W, id, soundFile, nts.Alttext);
                if (cm.Foundation.DebuggingLog.AspectSwitchedOn(MultimediaModule.MultimediaCreationsDa))
                    cm.Foundation.Log("Created sound effect <%W> = filename '%N' = resource ID %d\n", W, wn, id);
            }
        }
    }

    public static int NewBaseKindNotify(CompilerModule cm, Kind? newBase, TextStream? name, Wording W)
    {
        if (Str.EqWideString(name, "SOUND_NAME_TY"))
        {
            cm.Multimedia.KSoundName = newBase;
            return 1;
        }
        return 0;
    }

    public static Instance? SoundsCreate(CompilerModule cm, Wording W, int id, Filename? soundFile, int alt)
    {
        var m = cm.Multimedia;
        m.AllowSoundCreations = 1;
        Assert.True(cm, PropositionsAbstract.ToCreateSomething(cm, m.KSoundName, W), Certainty.CertainCe);
        m.AllowSoundCreations = 0;
        var I = Instances.Latest(cm);
        var sd = (SoundsData)I!.AsSubject!.AdditionalDataForFeatures[m.SoundsFeature!.AllocationId]!;
        sd.FilenameOfSoundFile = soundFile;
        sd.Name = W;
        sd.SoundNumber = id;
        sd.AltDescription = alt;
        sd.AsInstance = I;
        return I;
    }

    public static int NewNamedInstanceNotify(CompilerModule cm, Instance? I)
    {
        var m = cm.Multimedia;
        if ((m.KSoundName is not null) && KindsK.Eq(Instances.ToKind(cm, I), m.KSoundName))
        {
            if (m.AllowSoundCreations == 0)
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_BackdoorSoundCreation", SoundEffectsW, 181),
                    "this is not the way to create a new sound name",
                    "which should be done with a special 'Sound ... is the file ...' " +
                    "sentence.");
            I!.AsSubject!.AdditionalDataForFeatures[m.SoundsFeature!.AllocationId] =
                cm.Foundation.Memory.Create<SoundsData>();
            return 1;
        }
        return 0;
    }

    public static void WriteSoundsManifest(CompilerModule cm, TextStream? OUT)
    {
        if (!Features.IsActive(cm.Multimedia.SoundsFeature!)) return;
        var f = cm.Foundation;
        if (f.Memory.NumberCreated<SoundsData>() == 0) return;
        f.WriteTo(OUT, "<key>Sounds</key>\n");
        f.WriteTo(OUT, "<dict>\n"); Streams.Indent(OUT);
        foreach (var sd in f.Memory.LoopOver<SoundsData>())
        {
            f.WriteTo(OUT, "<key>%d</key>\n", sd.SoundNumber);
            var rel = Str.New();
            Filenames.ToTextRelative(rel, sd.FilenameOfSoundFile, Projects.MaterialsPath(Task.Project(cm)));
            f.WriteTo(OUT, "<string>%S</string>\n", rel);
        }
        Streams.Outdent(OUT, f.Errors.HaveOccurred); f.WriteTo(OUT, "</dict>\n");
    }

    public static void WriteBlurbCommands(CompilerModule cm, TextStream? OUT)
    {
        if (!Features.IsActive(cm.Multimedia.SoundsFeature!)) return;
        var f = cm.Foundation;
        foreach (var sd in f.Memory.LoopOver<SoundsData>())
        {
            var desc = WideText.FromString("");
            if (sd.AltDescription >= 0)
                desc = cm.Words.Lexer.WordText(sd.AltDescription);
            if (desc.Length > 0)
                f.WriteTo(OUT, "sound %d \"%f\" \"%N\"\n",
                    sd.SoundNumber, sd.FilenameOfSoundFile, sd.AltDescription);
            else
                f.WriteTo(OUT, "sound %d \"%f\"\n", sd.SoundNumber, sd.FilenameOfSoundFile);
        }
    }

    public static void WriteCopyCommands(CompilerModule cm, ReleaseInstructions? rel)
    {
        if (!Features.IsActive(cm.Multimedia.SoundsFeature!)) return;
        foreach (var sd in cm.Foundation.Memory.LoopOver<SoundsData>())
            IfReleaseInstructions.AddAuxFile(cm, rel, sd.FilenameOfSoundFile,
                Task.ReleasedSoundsPath(cm), WideText.FromString("--"), IFModule.SeparateSoundsPayload);
    }
}
