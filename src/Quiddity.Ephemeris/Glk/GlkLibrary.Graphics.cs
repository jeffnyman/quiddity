// Derived from Rezrov: src/Rezrov.Glulx/Glk/GlkLibrary.Graphics.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

using Quiddity.Ephemeris.Dispatch;
using static Quiddity.Ephemeris.Glk.GlkConst;

namespace Quiddity.Ephemeris.Glk;

/// <summary>
/// The pictures a story draws: measuring them, and drawing them and rectangles of color in
/// graphics windows and among the text of text buffers.
/// </summary>
/// <remarks>
/// A picture is a resource of the story's Blorb file, named by number, and what format it is
/// in is the library's business rather than the story's: here, the host's, which is handed
/// the picture's data with its size and draws it. gestalt_DrawImage answers for each type of
/// window separately, as the host says.
/// </remarks>
public sealed partial class GlkLibrary
{
    private readonly Dictionary<uint, GlkImage?> images = [];

    /// <summary>Whether pictures can be drawn anywhere at all: what gestalt_Graphics answers.</summary>
    private bool CanDrawImages => host.CanDrawImages(wintype_Graphics) || host.CanDrawImages(wintype_TextBuffer);

    /// <summary>A picture, read once from the Blorb file and kept, or null if there is no such picture.</summary>
    private GlkImage? Image(uint image)
    {
        if (images.TryGetValue(image, out var known))
            return known;

        GlkImage? found = null;
        var info = new GiblorbImageInfo();
        if (blorbMap is not null
            && GiBlorb.GiblorbLoadImageInfo(this, blorbMap, image, info) == GiBlorb.giblorb_err_None
            && LoadResource(GiBlorb.giblorb_ID_Pict, image) is { } resource)
        {
            found = new GlkImage(resource, (int)Math.Min(info.Width, int.MaxValue), (int)Math.Min(info.Height, int.MaxValue));
        }

        images[image] = found;
        return found;
    }

    /// <summary>
    /// The size a picture is stored at. A host that cannot draw knows of no pictures, since a
    /// size answered here would have the story lay out a display it then cannot draw on.
    /// </summary>
    public override uint ImageGetInfo(uint image, Ptr<uint> width, Ptr<uint> height)
    {
        if (!CanDrawImages || Image(image) is not { } picture)
            return 0;
        if (!width.IsNull)
            width.Value = (uint)picture.Width;
        if (!height.IsNull)
            height.Value = (uint)picture.Height;
        return 1;
    }

    public override uint ImageDraw(GlkWindow? win, uint image, int val1, int val2) =>
        Draw(win, image, val1, val2, null, "image_draw");

    public override uint ImageDrawScaled(GlkWindow? win, uint image, int val1, int val2, uint width, uint height) =>
        Draw(win, image, val1, val2, ((int)Math.Min(width, int.MaxValue), (int)Math.Min(height, int.MaxValue)), "image_draw_scaled");

    /// <summary>
    /// Draws a picture: in a graphics window at a place, and in a text buffer with an
    /// alignment, at its own size or the size given. Returns 1 if it was drawn.
    /// </summary>
    private uint Draw(GlkWindow? win, uint image, int val1, int val2, (int Width, int Height)? size, string function)
    {
        if (LiveWindow(win, function) is not { } window)
            return 0;
        if (!host.CanDrawImages(window.Type) || window is not (GraphicsWindow or TextBufferWindow))
        {
            Warn(function + ": the window cannot show pictures.");
            return 0;
        }

        if (Image(image) is not { } picture)
        {
            Warn(function + ": there is no picture " + image + ".");
            return 0;
        }

        var (width, height) = size ?? (picture.Width, picture.Height);

        if (window is GraphicsWindow)
        {
            // A picture of no width or height draws nothing, which is not a failure to draw it.
            if (width > 0 && height > 0)
                Host.ImageDrawn(window.Id, picture, val1, val2, width, height);
            return 1;
        }

        // In a text buffer the first value is the alignment, and the second is unused; any
        // alignment but the five is taken as inline-up. The picture takes the hyperlink of the
        // window's stream, as the text around it does.
        var alignment = val1 is >= (int)imagealign_InlineUp and <= (int)imagealign_MarginRight ? (uint)val1 : imagealign_InlineUp;
        return Host.ImageInline(window.Id, picture, alignment, width, height, window.Stream.Link) ? 1u : 0u;
    }

    /// <summary>A rectangle of a graphics window painted a color (whose top eight bits are dropped).</summary>
    public override void WindowFillRect(GlkWindow? win, uint color, int left, int top, uint width, uint height)
    {
        if (Graphics(win, "window_fill_rect") is { } window)
            Host.RectFilled(window.Id, color & 0x00FFFFFF, left, top, Extent(width), Extent(height));
    }

    /// <summary>A rectangle of a graphics window painted its background color.</summary>
    public override void WindowEraseRect(GlkWindow? win, int left, int top, uint width, uint height)
    {
        if (Graphics(win, "window_erase_rect") is { } window)
            Host.RectErased(window.Id, left, top, Extent(width), Extent(height));
    }

    /// <summary>
    /// The color a graphics window's clears and erasures paint from now on; nothing already
    /// painted changes.
    /// </summary>
    public override void WindowSetBackgroundColor(GlkWindow? win, uint color)
    {
        if (Graphics(win, "window_set_background_color") is not { } window)
            return;
        window.Background = color & 0x00FFFFFF;
        Host.BackgroundColorSet(window.Id, window.Background);
    }

    /// <summary>
    /// A flow break in a text buffer: an invisible mark in the text, which the host works
    /// out the effect of whenever it lays the text out. Other windows ignore it.
    /// </summary>
    public override void WindowFlowBreak(GlkWindow? win)
    {
        if (LiveWindow(win, "window_flow_break") is TextBufferWindow window)
            Host.FlowBreak(window.Id);
    }

    private GraphicsWindow? Graphics(GlkWindow? win, string function)
    {
        if (LiveWindow(win, function) is not { } window)
            return null;
        if (window is GraphicsWindow graphics)
            return graphics;
        Warn(function + ": not a graphics window.");
        return null;
    }

    /// <summary>A width or height given unsigned, as a signed count no larger than one can be.</summary>
    private static int Extent(uint size) => size > int.MaxValue ? int.MaxValue : (int)size;
}
