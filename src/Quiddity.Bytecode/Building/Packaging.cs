// Ported from Inform 7, inter/building-module: Chapter 1/Packaging.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Building;

/// <summary>
/// A request for a package which may not yet exist (upstream's <c>package_request</c>):
/// it is made "incarnate" as a real Inter package only when something is put in it.
/// </summary>
public sealed class PackageRequest
{
    public InterTree Tree { get; internal set; } = null!;
    public InterName? EventualName { get; internal set; }
    public InterSymbol? EventualType { get; internal set; }
    public InterPackage? ActualPackage { get; internal set; }
    public PackageRequest? ParentRequest { get; internal set; }

    /// <summary>Upstream's <c>write_position</c>, held by value: assignments copy into it.</summary>
    public InterBookmark WritePosition { get; } = new();

    internal List<InterNameGenerator>? InameGenerators;
}

/// <summary>
/// Where packaging is currently writing (upstream's <c>packaging_state</c>, a value):
/// a pointer to a bookmark, and the enclosing package request.
/// </summary>
public struct PackagingState
{
    public InterBookmark? SavedBookmark;
    public PackageRequest? SavedEnclosure;
}

/// <summary>Upstream's <c>Packaging::</c>.</summary>
public static class Packaging
{
    /// <summary>Upstream's <c>MAX_PACKAGING_ENTRY_DEPTH</c>.</summary>
    public const int MaxPackagingEntryDepth = 128;

    public static PackageRequest Request(InterTree I, InterName? name, InterSymbol? pt)
    {
        var R = new PackageRequest
        {
            Tree = I,
            EventualName = name,
            EventualType = pt,
            ParentRequest = InterNames.Location(name),
            InameGenerators = null,
            ActualPackage = null,
        };
        Bookmarks.Assign(R.WritePosition, InterBookmark.AtStartOfThisRepository(I));
        return R;
    }

    /// <summary>The logger <c>$X</c>, which writes to the debugging log whatever the stream, as upstream does.</summary>
    public static void Log(BuildingModule b, TextStream? OUT, PackageRequest? R)
    {
        var f = b.Foundation;
        if (R is null) f.Log("<null-package>");
        else
        {
            var c = 0;
            while (R is not null)
            {
                if (c++ > 0) f.Log("\\");
                if (R.ActualPackage is not null)
                    f.Log("%S", InterPackage.Name(R.ActualPackage));
                else
                    f.Log("'%n'", R.EventualName);
                R = R.ParentRequest;
            }
        }
    }

    public static PackagingState Stateless() => new() { SavedBookmark = null, SavedEnclosure = null };

    public static InterBookmark PushState(InterTree I, InterBookmark IBM)
    {
        if (I.Site.PackagingEntrySp >= MaxPackagingEntryDepth)
            InternalErrorException.Raise("package stack overflow", "inter/building-module/Chapter 1/Packaging.w", 97);
        var slot = I.Site.PackagingEntryStack[I.Site.PackagingEntrySp++];
        Bookmarks.Assign(slot, IBM);
        return slot;
    }

    public static void PopState(InterTree I)
    {
        if (I.Site.PackagingEntrySp <= 0)
            InternalErrorException.Raise("package stack underflow", "inter/building-module/Chapter 1/Packaging.w", 104);
        I.Site.PackagingEntrySp--;
    }

    public static InterBookmark? At(InterTree I) => I.Site.CurrentState.SavedBookmark;

    public static void SetAt(InterTree I, InterBookmark to) => Bookmarks.Assign(I.Site.CurrentState.SavedBookmark!, to);

    public static PackageRequest? Enclosure(InterTree I) => I.Site.CurrentState.SavedEnclosure;

    public static void InitialiseState(InterTree I)
    {
        I.Site.CurrentState.SavedBookmark = PushState(I, InterBookmark.AtStartOfThisRepository(I));
        I.Site.CurrentState.SavedEnclosure = null;
    }

    public static void SetState(InterTree I, InterBookmark? to, PackageRequest? PR)
    {
        I.Site.CurrentState.SavedBookmark = to;
        while (PR is not null && PR.ParentRequest is not null && !LargeScale.PackageTypeEnclosing(PR.EventualType))
            PR = PR.ParentRequest;
        I.Site.CurrentState.SavedEnclosure = PR;
    }

    public static InterBookmark Bubble(InterTree I)
    {
        Produce.Nop(I);
        var b = InterBookmark.Snapshot(At(I)!);
        Produce.Nop(I);
        return b;
    }

    public static InterBookmark BubbleAt(InterBookmark IBM)
    {
        Produce.NopAt(IBM, 2);
        var b = InterBookmark.Snapshot(IBM);
        Produce.NopAt(IBM, 2);
        return b;
    }

    public static PackagingState EnterHomeOf(InterName? N) => Enter(InterNames.Location(N));

    public static PackagingState Enter(PackageRequest? R)
    {
        if (R is null) InternalErrorException.Raise("no such package request", "inter/building-module/Chapter 1/Packaging.w", 219);
        var b = BuildingModule.Of(R!.Tree);
        b.Foundation.LogIf(b.PackagingDA, "Entering $X\n", R);
        var save = R.Tree.Site.CurrentState;
        Incarnate(R);
        SetState(R.Tree, R.WritePosition, Enclosure(R.Tree));
        var bubble = PushState(R.Tree, Bubble(R.Tree));
        SetState(R.Tree, bubble, R);
        b.Foundation.LogIf(b.PackagingDA, "[%d] Current enclosure is $X\n",
            R.Tree.Site.PackagingEntrySp, Enclosure(R.Tree));
        return save;
    }

    public static void Exit(InterTree I, PackagingState save)
    {
        SetState(I, save.SavedBookmark, save.SavedEnclosure);
        PopState(I);
        var b = BuildingModule.Of(I);
        b.Foundation.LogIf(b.PackagingDA, "[%d] Back to $X\n", I.Site.PackagingEntrySp, Enclosure(I));
    }

    public static InterPackage? Incarnate(PackageRequest? R)
    {
        if (R is null) InternalErrorException.Raise("can't incarnate null request", "inter/building-module/Chapter 1/Packaging.w", 246);
        if (R!.ActualPackage is null)
        {
            var I = R.Tree;
            var b = BuildingModule.Of(I);
            b.Foundation.LogIf(b.PackagingDA, "Request to make incarnate $X\n", R);
            var E = Enclosure(I);
            if (R.ParentRequest is not null)
            {
                Incarnate(R.ParentRequest);
                var saveIRS = At(I);
                SetState(I, R.ParentRequest.WritePosition, E);
                var packageBubble = Bubble(I);
                SetState(I, packageBubble, E);
                R.ActualPackage = Produce.MakeAndSetPackage(I, R.EventualName, R.EventualType);
                Bookmarks.Assign(R.WritePosition, Bubble(I));
                SetState(I, saveIRS, E);
            }
            else
            {
                var packageBubble = Bubble(I);
                packageBubble = Bubble(I);
                var saveIRS = At(I);
                SetState(I, packageBubble, E);
                R.ActualPackage = Produce.MakeAndSetPackage(I, R.EventualName, R.EventualType);
                Bookmarks.Assign(R.WritePosition, Bubble(I));
                SetState(I, saveIRS, E);
            }
            b.Foundation.LogIf(b.PackagingDA, "Made incarnate $X bookmark $5\n", R, R.WritePosition);
        }
        return R.ActualPackage;
    }

    public static InterName Function(InterTree I, InterName? functionIname, TextStream? translation)
    {
        var P = Request(I, functionIname, LargeScale.PackageType(I, Str.Literal("_function")));
        var iname = InterNames.ExplicitlyNamed(Str.Literal("call"), P);
        if (translation is not null) InterNames.SetTranslation(iname, translation);
        return iname;
    }

    public static bool HousedInFunction(InterTree I, InterName? iname)
    {
        if (iname is null) return false;
        var P = InterNames.Location(iname);
        if (P is null) return false;
        return P.EventualType == LargeScale.PackageType(I, Str.Literal("_function"));
    }

    public static InterName DatumText(InterTree I, InterName? functionIname, TextStream? identifier)
    {
        var P = Request(I, functionIname, LargeScale.PackageType(I, Str.Literal("_data")));
        return InterNames.ExplicitlyNamed(identifier, P);
    }

    public static InterName MakeInameWithin(PackageRequest? R, TextStream? whatFor)
    {
        if (R is null) InternalErrorException.Raise("no request", "inter/building-module/Chapter 1/Packaging.w", 320);
        R!.InameGenerators ??= [];

        foreach (var existing in R.InameGenerators)
            if (Str.Eq(whatFor, existing.NameStem))
                return InterNames.GeneratedIn(existing, -1, Wordings.EmptyWording, R);

        var gen = InterNames.MultipleUseGenerator(null, whatFor, null);
        R.InameGenerators.Add(gen);
        return InterNames.GeneratedIn(gen, -1, Wordings.EmptyWording, R);
    }

    public static void ClearSiteData(InterTree I)
    {
        var B = I.Site;
        B.CurrentState = Stateless();
        B.PackagingEntrySp = 0;
        InitialiseState(I);
    }
}
