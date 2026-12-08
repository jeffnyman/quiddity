// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

namespace Quiddity;

/// <summary>What a resource of a story's Blorb is used as.</summary>
public enum ResourceKind
{
    /// <summary>A picture, as <see cref="ImageDrawn"/> names it.</summary>
    Picture,

    /// <summary>A sound, as <see cref="SoundPlayed"/> names it.</summary>
    Sound,
}

/// <summary>
/// A picture or sound of a story, as its Blorb holds it, for a host to show or play (see
/// <see cref="PlaySession.GetResource"/>).
/// </summary>
/// <param name="Kind">What it is used as.</param>
/// <param name="Number">Its resource number.</param>
/// <param name="ChunkType">
/// The Blorb chunk type it is stored as: <c>PNG </c> or <c>JPEG</c> for a picture; <c>OGGV</c>,
/// <c>FORM</c> (an AIFF file) or <c>MOD </c> for a sound.
/// </param>
/// <param name="Data">The file it was made from: a PNG, JPEG, Ogg Vorbis, AIFF or MOD file.</param>
public sealed record StoryResource(ResourceKind Kind, int Number, string ChunkType, ReadOnlyMemory<byte> Data)
{
    /// <summary>
    /// The media type of <see cref="Data"/>, such as <c>image/png</c>, or
    /// <c>application/octet-stream</c> for a chunk type with none.
    /// </summary>
    public string MediaType => ChunkType switch
    {
        "PNG " => "image/png",
        "JPEG" => "image/jpeg",
        "OGGV" => "audio/ogg",
        "FORM" => "audio/aiff",
        "MOD " => "audio/mod",
        _ => "application/octet-stream",
    };
}
