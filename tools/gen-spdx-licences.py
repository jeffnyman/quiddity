"""Convert the licence table in inweb's SPDX Licences.w into C#."""
import re
import sys

src = open(sys.argv[1], encoding="utf-8").read()
pat = re.compile(r'LicenceData::new_licence\(I"([^"\\]*)",\s*I"([^"\\]*)", (TRUE|FALSE)\);')
entries = pat.findall(src)
count = src.count("LicenceData::new_licence(")
assert count == len(entries), (count, len(entries))


def tangled(text):
    # inweb's tangler writes each character outside ASCII in an I-literal as "?",
    # so these are the names the reference build actually holds.
    return "".join(c if ord(c) < 128 else "?" for c in text)


lines = []
for lid, name, deprecated in entries:
    lines.append(f'        ("{tangled(lid)}", "{tangled(name)}", {deprecated.lower()}),')

out = """// Ported from inweb, foundation module: Chapter 7/SPDX Licences.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.
//
// The table is generated mechanically from upstream's sequence of calls, one
// entry per call, in the same order. As in the reference build, whose tangler
// turns each non-ASCII character of a text literal into "?", names hold "?"
// where upstream's source has an en dash.

namespace Quiddity.Foundation;

/// <summary>
/// The standard set of open source licences maintained by SPDX (upstream's
/// <c>SPDXLicences::</c>), from version 747753e of the SPDX data, dated 2024-04-24.
/// </summary>
public static class SpdxLicences
{
    /// <summary>Creates every licence, in upstream's order.</summary>
    public static void Create(LicenceData licences)
    {
        foreach (var (id, name, deprecated) in Table)
            licences.NewLicence(Str.Literal(id), Str.Literal(name), deprecated);
    }

    private static readonly (string Id, string Name, bool Deprecated)[] Table =
    [
""" + "\n".join(lines) + """
    ];
}
"""
with open(sys.argv[2], "w", encoding="utf-8", newline="\n") as f:
    f.write(out)
print(len(entries))
