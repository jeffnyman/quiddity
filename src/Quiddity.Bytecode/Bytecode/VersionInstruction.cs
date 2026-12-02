// Ported from Inform 7, inter/bytecode-module: Chapter 6/The Version Construct.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>
/// The version pseudo-construct (upstream's <c>VersionInstruction::</c>): it checks the version of textual Inter being read.
/// </summary>
public static class VersionInstruction
{
    public static void DefineConstruct(BytecodeModule m)
    {
        var IC = InterInstruction.CreateConstruct(m, InterInstruction.VersionIst, "version");
        InterInstruction.SpecifySyntax(IC, "version TOKEN");
        InterInstruction.Permit(IC, InterInstruction.OutsideOfPackagesIcup);
        IC.Read = Read;
        IC.Verify = Verify;
    }

    private static void Verify(InterConstruct IC, InterTreeNode P, InterPackage? owner, ref InterErrorMessage? E) =>
        E = Inode.Error(P, "VERSION_IST structures cannot exist", null);

    private static void Read(InterConstruct IC, InterBookmark IBM, InterLineParse ilp, InterErrorLocation eloc, ref InterErrorMessage? E)
    {
        var fileVersion = VersionNumbers.FromText(ilp.Mr.Exp[0]);
        if (!InterVersion.CheckReadable(fileVersion))
        {
            var currentVersion = InterVersion.Current();
            var erm = Str.New();
            InterBookmark.Tree(IBM)!.Module.Foundation.WriteTo(erm,
                "file holds Inter written for specification v%v, but I expect v%v", fileVersion, currentVersion);
            E = InterErrors.Plain(erm, eloc);
        }
    }
}
