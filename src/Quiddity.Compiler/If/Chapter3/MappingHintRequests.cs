// Ported from Inform 7, if module: Chapter 3/Mapping Hint Requests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>mapping_hint</c>.</summary>
public sealed class MappingHint : Allocated
{
    public Instance? From;
    public Instance? To;
    public Instance? Dir;
    public Instance? AsDir;
    public WideText Name;
    public int ScopeLevel;
    public Instance? ScopeI;
    public int IsInteger;
    public WideText PutString;
    public int PutInteger;
    public WideText Annotation;
    public int PointSize;
    public WideText Font;
    public WideText Colour;
    public int AtOffset;
    public Instance? OffsetFrom;
}

public sealed partial class IFModule
{
    public const int TraverseForMap1Smft = 6; // TRAVERSE_FOR_MAP1_SMFT
    public const int NoImw = 0; // NO_IMW
    public const int EpsfileImw = 1; // EPSFILE_IMW
    public const int MappedAsImw = 2; // MAPPED_AS_IMW
    public const int MappedImw = 3; // MAPPED_IMW
    public const int SettingImw = 4; // SETTING_IMW
    public const int RubricImw = 5; // RUBRIC_IMW
    public const int RubricSize = 1; // RUBRIC_SIZE
    public const int RubricFont = 2; // RUBRIC_FONT
    public const int RubricColour = 3; // RUBRIC_COLOUR
    public const int RubricOffset = 4; // RUBRIC_OFFSET
    public const int RubricPosition = 5; // RUBRIC_POSITION
    public const int FirstRoomMapScope = 1; // FIRST_ROOM_MAP_SCOPE
    public const int LevelMapScope = 2; // LEVEL_MAP_SCOPE
    public const int KindMapScope = 3; // KIND_MAP_SCOPE
    public const int InstanceMapScope = 4; // INSTANCE_MAP_SCOPE
    public const int EntireMapScope = 5; // ENTIRE_MAP_SCOPE
    public const int ErroneousOffsetValue = 100000000; // ERRONEOUS_OFFSET_VALUE

    public ParseNode? IndexMapWithP; // index_map_with_p
}

public sealed partial class IFNonterminals
{
    /// <summary>Upstream's Preform variables for map hints.</summary>
    public Instance? InstanceX, InstanceY, InstanceDir, InstanceIscope;
    public Kind? KindKscope;
    public WideText Partext;
    public int Scoping, Msvtype, Parindex, Level, Msvalue, Msword, Rsize, Rfont, Rcol, Roff, Edge;

    private int DirectionNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                x = r[1]; xp = rp[1];
                if (Instances.OfKind(cm, (Instance?)rp[1], cm.If.KDirection) == 0) return 0;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int IndexMapSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        var p = cm.If.IndexMapWithP;
        switch (r[0])
        {
            case 0: x = IFModule.EpsfileImw; break;
            case 1: x = IFModule.MappedAsImw; InstanceX = (Instance?)rp[1]; InstanceY = (Instance?)rp[2]; break;
            case 2:
                CoreStandardProblems.MapProblem(cm, MappingHints.P("PM_MapDirectionClue", 73),
                    p, "You can only say 'Index map with D mapped as E.' " +
                    "when D and E are directions.");
                x = IFModule.NoImw;
                break;
            case 3: x = IFModule.MappedImw; InstanceX = (Instance?)rp[1]; InstanceY = (Instance?)rp[2]; break;
            case 4:
                CoreStandardProblems.MapProblem(cm, MappingHints.P("PM_MapPlacement", 79),
                    p, "The map placement hint should either have the form 'Index map with X " +
                    "mapped east of Y' or 'Index map with X mapped above/below Y'.");
                x = IFModule.NoImw;
                break;
            case 5: x = MappingHints.Setting(cm, r[1]); Scoping = r[1]; Msvtype = r[2]; break;
            case 6:
                CoreStandardProblems.MapProblem(cm, MappingHints.P("PM_MapSettingTooLong", 85),
                    p, "The value supplied has to be a single item, a number, a word " +
                    "or some text in double-quotes: this looks too long to be right.");
                x = IFModule.NoImw;
                break;
            case 7:
                MappingHints.MapSettingOfUnknown(cm);
                x = IFModule.NoImw;
                break;
            case 8: x = IFModule.RubricImw; break;
            case 9:
                CoreStandardProblems.MapProblem(cm, MappingHints.P("PM_MapHintUnknown", 95),
                    p, "The general form for this is 'Index map with ...' and then a " +
                    "list of clues, such as 'the Ballroom mapped east of the Terrace', " +
                    "or 'room-size of the Ballroom set to 100'.");
                x = IFModule.NoImw;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int MapPositioningC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var m = Module!.If;
        switch (r[0])
        {
            case 0: x = 1; xp = rp[2]; InstanceDir = (Instance?)rp[1]; break;
            case 1: x = 1; xp = rp[1]; InstanceDir = m.IUp; break;
            case 2: x = 1; xp = rp[1]; InstanceDir = m.IDown; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int MapSettingC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = r[2]; Partext = (WideText)rp[1]!; Parindex = r[1]; break;
            case 1: x = IFModule.EntireMapScope; Partext = (WideText)rp[1]!; Parindex = r[1]; break;
            case 2:
                CoreStandardProblems.MapProblem(cm, MappingHints.P("PM_MapSettingUnknown", 153),
                    cm.If.IndexMapWithP, "The parameter has to be one of the fixed named set given in " +
                    "the documentation, like 'room-name'. All parameters are one " +
                    "word, but many are hyphenated. (Also, note that 'colour' has the " +
                    "Canadian/English spelling, not the American one 'color'.)");
                x = IFModule.NoImw;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int MapSettingScopeC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[2]; xp = rp[2]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int MapSettingScopeUnarticledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = IFModule.FirstRoomMapScope; break;
            case 1: x = IFModule.LevelMapScope; Level = r[1]; break;
            case 2: x = IFModule.KindMapScope; KindKscope = (Kind?)rp[1]; break;
            case 3: x = IFModule.InstanceMapScope; InstanceIscope = (Instance?)rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int MapParameterR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        int i;
        var parameterName = cm.Words.Lexer.WordText(Wordings.FirstWn(w));
        if ((Wordings.Length(w) == 1) &&
            ((i = ConfigureIndexMap.GetMapVariableIndexFromWchar(parameterName.ToString())) >= 0))
        {
            x = i; xp = parameterName;
            return 1;
        }
        return 0;
    }

    private int MapSettingValueC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = ConfigureIndexMap.IntMdt; Msvalue = r[1]; Msword = Wordings.FirstWn(w); break;
            case 1: x = ConfigureIndexMap.TextMdt; Msvalue = r[1]; Msword = Wordings.FirstWn(w); break;
            case 2: x = ConfigureIndexMap.BoolMdt; Msvalue = r[1]; Msword = Wordings.FirstWn(w); break;
            case 3:
                x = ConfigureIndexMap.OffMdt; Msvalue = r[1]; Msword = Wordings.FirstWn(w);
                if (r[1] == IFModule.ErroneousOffsetValue) return 0;
                break;
            case 4: x = -1; Msword = Wordings.FirstWn(w); /* leads to a problem message later */ break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int MapSettingBooleanC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 1; break;
            case 1: x = 0; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int MapOffsetR(Wording w, ref int x, ref object? xp)
    {
        x = MappingHints.ParseEpsMapOffset(Module!, w);
        return 1;
    }

    private int MapRubricC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = IFModule.RubricSize; Rsize = r[1]; Edge = Wordings.FirstWn(MapRubric.RangeResult[1]); break;
            case 1: x = IFModule.RubricFont; Rfont = r[1]; Edge = Wordings.FirstWn(MapRubric.RangeResult[2]); break;
            case 2: x = IFModule.RubricColour; Rcol = r[1]; Edge = Wordings.FirstWn(MapRubric.RangeResult[2]); break;
            case 3: x = IFModule.RubricOffset; Roff = r[1]; Edge = Wordings.FirstWn(MapRubric.RangeResult[1]); break;
            case 4: x = IFModule.RubricPosition; Roff = r[1]; Edge = Wordings.FirstWn(MapRubric.RangeResult[1]); break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class MappingHints
{
    internal static Sigil P(string name, int line) =>
        new(name, "inform7/if-module/Chapter 3/Mapping Hint Requests.w", line);

    public static void TraverseForMapParameters(CompilerModule cm) =>
        SyntaxTree.Traverse(Task.SyntaxTree(cm)!, pn => LookForMapParameters(cm, pn));

    public static void LookForMapParameters(CompilerModule cm, ParseNode? p)
    {
        if ((Node.GetType(p) == NodeType.SentenceNt) && (p!.Down is not null))
        {
            MajorNodes.TrySpecialMeaning(cm, IFModule.TraverseForMap1Smft, p.Down);
        }
    }

    public static int IndexMapWithSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs)
    {
        var OW = (NPs is not null) ? NPs[1] : Wordings.EmptyWording;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft:
                cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpArticledList, OW);
                V!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                return 1;
            case IFModule.TraverseForMap1Smft:
                NewMapHintSentence(cm, V!.Next);
                break;
        }
        return 0;
    }

    public static int Setting(CompilerModule cm, int N)
    {
        if (N == IFModule.NoImw) return N;
        return IFModule.SettingImw;
    }

    /// <summary>Upstream's paragraph "Issue PM_MapSettingOfUnknown problem".</summary>
    internal static void MapSettingOfUnknown(CompilerModule cm) =>
        CoreStandardProblems.MapProblem(cm, P("PM_MapSettingOfUnknown", 395),
            cm.If.IndexMapWithP, "The parameter has to be 'of' either 'the first room' " +
            "or a specific named room (beware ambiguities!) or " +
            "a level such as 'level 0' (the first room is by " +
            "definition on level 0), or a region, or a kind of room.");

    public static void NewMapHintSentence(CompilerModule cm, ParseNode? p)
    {
        var m = cm.If;
        var nt = m.Nonterminals;
        if (Node.GetType(p) == Diagrams.AndNt)
        {
            NewMapHintSentence(cm, p!.Down);
            NewMapHintSentence(cm, p.Down!.Next);
            return;
        }
        cm.Syntax.CurrentSentence = p;
        m.IndexMapWithP = p;

        cm.Words.Preform.ParseNtAgainstWordRange(nt.IndexMapSentenceSubject, Node.GetText(p));
        switch (cm.Words.Nonterminals.MostRecentResult)
        {
            case IFModule.EpsfileImw:
                cm.Core.WriteEpsFormatMap = 1;
                break;
            case IFModule.MappedAsImw:
                MapDirectionAsIf(cm, nt.InstanceX, nt.InstanceY);
                break;
            case IFModule.MappedImw:
                {
                    if (Instances.OfKind(cm, nt.InstanceDir, m.KDirection) == 0)
                    {
                        CoreStandardProblems.MapProblem(cm, P("PM_MapPlacementDirection", 250),
                            p, "The direction given as a hint for map placement wasn't " +
                            "one that I know of.");
                        return;
                    }

                    var I = nt.InstanceX;
                    var I2 = nt.InstanceY;
                    var exit = nt.InstanceDir;

                    if ((I is null) || (Spatial.ObjectIsARoom(cm, I) == 0))
                    {
                        CoreStandardProblems.MapProblem(cm, P("PM_MapFromNonRoom", 261),
                            p, "The first-named thing must be a room (beware ambiguities!).");
                        return;
                    }
                    if ((I2 is null) || (Spatial.ObjectIsARoom(cm, I2) == 0))
                    {
                        CoreStandardProblems.MapProblem(cm, P("PM_MapToNonRoom", 266),
                            p, "The second-named thing must be a room (beware ambiguities!).");
                        return;
                    }
                    if (!SpatialMap.DirectionIsLateral(Map.Data(cm, exit).DirectionIndex, null))
                    {
                        CoreStandardProblems.MapProblem(cm, P("PM_MapNonLateral", 271),
                            p, "The direction given as a hint for map placement must be " +
                            "a lateral direction (not up, down, above, below, inside " +
                            "or outside).");
                        return;
                    }
                    MapNextTo(cm, I, exit, I2);
                }
                break;
            case IFModule.SettingImw:
                Setting(cm, p);
                break;
            case IFModule.RubricImw:
                Rubric(cm, p);
                break;
        }
    }

    /// <summary>Upstream's paragraph "Make a setting".</summary>
    private static void Setting(CompilerModule cm, ParseNode? p)
    {
        var m = cm.If;
        var nt = m.Nonterminals;
        var scopeLevel = 1000000;
        Instance? scopeI = null;
        Kind? scopeK = null;
        {
            var badScope = false;
            switch (nt.Scoping)
            {
                case IFModule.FirstRoomMapScope:
                    {
                        var first = Spatial.GetBenchmarkRoom(cm);
                        if (first is not null) scopeI = first;
                        break;
                    }
                case IFModule.LevelMapScope:
                    scopeLevel = nt.Level;
                    break;
                case IFModule.KindMapScope:
                    scopeK = nt.KindKscope;
                    if (!KindsBehaviour.IsSubkindOfObject(cm.Kinds, scopeK)) scopeK = null;
                    if ((scopeK is not null) &&
                        (KindsBehaviour.IsObjectOfKind(cm.Kinds, scopeK, m.KRoom) ||
                            KindsBehaviour.IsObjectOfKind(cm.Kinds, scopeK, m.KRegion)))
                    {
                        cm.Foundation.LogIf(cm.Index.SpatialMapDA, "Setting for kind %u\n", scopeK);
                    }
                    else badScope = true;
                    break;
                case IFModule.InstanceMapScope:
                    if ((Spatial.ObjectIsARoom(cm, nt.InstanceIscope) != 0) ||
                        (Regions.ObjectIsARegion(cm, nt.InstanceIscope) != 0))
                        scopeI = nt.InstanceIscope;
                    if (scopeI is not null)
                    {
                        cm.Foundation.LogIf(cm.Index.SpatialMapDA, "Setting for object $O\n", scopeI);
                    }
                    else badScope = true;
                    break;
                case IFModule.EntireMapScope:
                    scopeK = m.KRoom;
                    break;
            }

            if (badScope)
            {
                MapSettingOfUnknown(cm);
                return;
            }
        }
        var parameterName = nt.Partext;
        var indexOfParameter = nt.Parindex;
        {
            var typeWanted = ConfigureIndexMap.TypeOfParameter(indexOfParameter);
            var typeFound = nt.Msvtype;
            var iWantedA = "";
            var wn = nt.Msword;
            switch (typeWanted)
            {
                case ConfigureIndexMap.IntMdt:
                    iWantedA = "an integer";
                    if (typeFound == ConfigureIndexMap.IntMdt)
                    {
                        PutMp(cm, parameterName, scopeLevel, scopeI, scopeK, default, nt.Msvalue);
                        return;
                    }
                    break;
                case ConfigureIndexMap.OffMdt:
                    iWantedA = "an offset in the form 34&-450";
                    if (typeFound == ConfigureIndexMap.OffMdt)
                    {
                        PutMp(cm, parameterName, scopeLevel, scopeI, scopeK, default, nt.Msvalue);
                        return;
                    }
                    break;
                case ConfigureIndexMap.BoolMdt:
                    iWantedA = "'on' or 'off'";
                    if (typeFound == ConfigureIndexMap.BoolMdt)
                    {
                        PutMp(cm, parameterName, scopeLevel, scopeI, scopeK, default, nt.Msvalue);
                        return;
                    }
                    break;
                case ConfigureIndexMap.TextMdt:
                    iWantedA = "some text in double-quotes";
                    if (typeFound == ConfigureIndexMap.TextMdt)
                    {
                        cm.Words.Word.Dequote(wn);
                        PutMp(cm, parameterName, scopeLevel, scopeI, scopeK, cm.Words.Lexer.WordText(wn), 0);
                        return;
                    }
                    break;
                case ConfigureIndexMap.FontMdt:
                    iWantedA = "a font name in double-quotes";
                    if (typeFound == ConfigureIndexMap.TextMdt)
                    {
                        cm.Words.Word.Dequote(wn);
                        PutMp(cm, parameterName, scopeLevel, scopeI, scopeK, cm.Words.Lexer.WordText(wn), 0);
                        return;
                    }
                    break;
                case ConfigureIndexMap.ColMdt:
                    iWantedA = "a colour name in double-quotes";
                    if (typeFound == ConfigureIndexMap.TextMdt)
                    {
                        cm.Words.Word.Dequote(wn);
                        var col = Quiddity.Foundation.Html.TranslateColourName(cm.Words.Lexer.WordText(wn).ToString());
                        if (col is not null)
                        {
                            PutMp(cm, parameterName, scopeLevel, scopeI, scopeK, WideText.FromString(col), 0);
                            return;
                        }
                    }
                    break;
                default: InternalErrorException.Raise("Unexpected map parameter data type", "inform7/if-module/Chapter 3/Mapping Hint Requests.w", 449); break;
            }
            CoreStandardProblems.MapProblemWantedBut(cm, P("PM_MapSettingTypeFailed", 451),
                p, iWantedA, wn);
        }
    }

    /// <summary>Upstream's paragraph "Make a rubric".</summary>
    private static void Rubric(CompilerModule cm, ParseNode? p)
    {
        var nt = cm.If.Nonterminals;
        var w = cm.Words;
        var RW = nt.IndexMapSentenceSubject.GetRW(1);
        var RESTW = nt.IndexMapSentenceSubject.GetRW(2);
        w.Word.Dequote(Wordings.FirstWn(RW));
        var annotation = w.Lexer.WordText(Wordings.FirstWn(RW));
        var pointSize = 12;
        var font = WideText.FromString("<font>");
        var colour = WideText.FromString("000000");
        var atOffset = 10001;
        Instance? offsetFrom = null;
        var i = Wordings.FirstWn(RESTW);
        while (i <= Wordings.LastWn(RESTW))
        {
            if (w.Preform.ParseNtAgainstWordRange(nt.MapRubric, Wordings.From(RESTW, i)) != 0)
            {
                i = nt.Edge;
                switch (w.Nonterminals.MostRecentResult)
                {
                    case IFModule.RubricSize:
                        pointSize = nt.Rsize;
                        break;
                    case IFModule.RubricFont:
                        w.Word.Dequote(nt.Rfont);
                        font = w.Lexer.WordText(nt.Rfont);
                        break;
                    case IFModule.RubricColour:
                        {
                            w.Word.Dequote(nt.Rcol);
                            var thec = Quiddity.Foundation.Html.TranslateColourName(w.Lexer.WordText(nt.Rcol).ToString());
                            if (thec is null)
                            {
                                CoreStandardProblems.MapProblem(cm, P("PM_MapUnknownColour", 320), p, "There's no such map colour.");
                                return;
                            }
                            colour = WideText.FromString(thec);
                        }
                        break;
                    case IFModule.RubricOffset:
                    case IFModule.RubricPosition:
                        {
                            if (nt.Roff == IFModule.ErroneousOffsetValue)
                            {
                                CoreStandardProblems.MapProblem(cm, P("PM_MapUnknownOffset", 327), p, "There's no such offset.");
                                return;
                            }
                            atOffset = nt.Roff;

                            if (w.Nonterminals.MostRecentResult == IFModule.RubricOffset)
                            {
                                var RW2 = Wordings.From(Node.GetText(p), i);
                                Instance? I = null;
                                if (w.Preform.ParseNtAgainstWordRange(cm.Knowledge.Nonterminals.InstanceOfObject, RW2) != 0)
                                    I = (Instance?)w.Nonterminals.MostRecentResultP;
                                i = Wordings.LastWn(RESTW) + 1;
                                if (I is null)
                                {
                                    CoreStandardProblems.MapProblem(cm, P("PM_MapUnknownOffsetBase", 338),
                                        p, "There's no such room to be offset from.");
                                    return;
                                }
                                offsetFrom = I;
                            }
                        }
                        break;
                }
            }
            else
            {
                CoreStandardProblems.MapProblem(cm, P("PM_MapBadRubric", 308),
                    p, "Unfortunately the details of that rubric seem to be " +
                    "in error (a lame message, but an accurate one).");
                break;
            }
        }
        MakeRubric(cm, annotation, pointSize, font, colour, atOffset, offsetFrom);
    }

    public static MappingHint? NewHint(CompilerModule cm)
    {
        var hint = cm.Foundation.Memory.Create<MappingHint>();
        hint.From = null;
        hint.To = null;
        hint.Dir = null;
        hint.AsDir = null;
        hint.Name = default;
        hint.ScopeLevel = 1000000;
        hint.ScopeI = null;
        hint.PutString = default;
        hint.PutInteger = 0;
        hint.IsInteger = 1;

        hint.Annotation = default;
        hint.PointSize = 0;
        hint.Font = default;
        hint.Colour = default;
        hint.AtOffset = 0;
        hint.OffsetFrom = null;

        return hint;
    }

    public static void MapDirectionAsIf(CompilerModule cm, Instance? I, Instance? I2)
    {
        var hint = NewHint(cm)!;
        hint.Dir = I; hint.AsDir = I2;
    }

    public static void MapNextTo(CompilerModule cm, Instance? I, Instance? exit, Instance? I2)
    {
        var hint = NewHint(cm)!;
        hint.Dir = exit; hint.From = I; hint.To = I2;
    }

    public static int ObjInRegion(CompilerModule cm, Instance? I, Instance? reg)
    {
        if ((I is null) || (reg is null)) return 0;
        if (Regions.Enclosing(cm, I) == reg) return 1;
        return ObjInRegion(cm, Regions.Enclosing(cm, I), reg);
    }

    public static void PutMp(CompilerModule cm, WideText name, int scopeLevel, Instance? scopeI, Kind? scopeK, WideText putString, int putInteger)
    {
        if (scopeI is not null)
        {
            if (Regions.ObjectIsARegion(cm, scopeI) != 0)
            {
                foreach (var rm in Instances.LoopOverInstances(cm, cm.If.KRoom))
                    if (ObjInRegion(cm, rm, scopeI) != 0)
                        PutMp(cm, name, scopeLevel, rm, null, putString, putInteger);
                return;
            }
            if (Spatial.ObjectIsARoom(cm, scopeI) == 0) return;
        }
        if (scopeK is not null)
        {
            foreach (var I in Instances.LoopOverInstances(cm, scopeK))
                PutMp(cm, name, scopeLevel, I, null, putString, putInteger);
            return;
        }

        var hint = NewHint(cm)!;
        hint.Name = name;
        hint.ScopeLevel = scopeLevel;
        hint.ScopeI = scopeI;
        hint.PutString = putString;
        if (!putString.IsNull) hint.IsInteger = 0;
        hint.PutInteger = putInteger;
    }

    public static void MakeRubric(CompilerModule cm, WideText annotation, int pointSize, WideText font, WideText colour, int atOffset, Instance? offsetFrom)
    {
        var hint = NewHint(cm)!;
        hint.Annotation = annotation;
        hint.PointSize = pointSize;
        hint.Font = font;
        hint.Colour = colour;
        hint.AtOffset = atOffset;
        hint.OffsetFrom = offsetFrom;
    }

    public static int ParseEpsMapOffset(CompilerModule cm, Wording W)
    {
        var offs = Str.New();
        cm.Foundation.WriteTo(offs, "%W", Wordings.OneWord(Wordings.FirstWn(W)));
        if (Str.Len(offs) >= 30) return IFModule.ErroneousOffsetValue;
        var mr = new MatchResults();
        int xbit, ybit;
        if (Regexp.Match(mr, offs, "(%c*?)&(%c*)"))
        {
            xbit = Str.Atoi(mr.Exp[0], 0);
            ybit = Str.Atoi(mr.Exp[1], 0);
            mr.DisposeOf();
        }
        else return IFModule.ErroneousOffsetValue;
        return xbit + ybit * 10000;
    }
}
