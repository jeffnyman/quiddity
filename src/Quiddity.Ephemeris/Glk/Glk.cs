// Ported from CheapGlk 1.0.6: glk.h and glkstart.h (the Glk API, as an abstract class).
// Copyright (c) 1998-2016 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Ephemeris.Glk;

/// <summary>
/// The Glk API (version 0.7.5), which a Glk library implements and a program such as Glulxe
/// calls. Each <c>glk_</c> function is a method named after it without the prefix:
/// <c>glk_window_open</c> is <see cref="WindowOpen"/>. C's types map as follows:
/// <c>winid_t</c>, <c>strid_t</c>, <c>frefid_t</c> and <c>schanid_t</c> to the
/// <see cref="GlkObject"/> subclasses (null for <c>NULL</c>); <c>char *</c> and
/// <c>unsigned char *</c> to <see cref="Ptr{T}"/> of <c>byte</c> and <c>glui32 *</c> to
/// <see cref="Ptr{T}"/> of <c>uint</c> (a null pointer for <c>NULL</c>; a C string ends at
/// its first zero, as in C); <c>event_t *</c>, <c>stream_result_t *</c>,
/// <c>glktimeval_t *</c> and <c>glkdate_t *</c> to the classes of those names (null for
/// <c>NULL</c>); <c>glui32</c> to <c>uint</c> and <c>glsi32</c> to <c>int</c>.
/// </summary>
#pragma warning disable CA1707 // C names, kept for traceability
public abstract class Glk
{
    // Callbacks set by the dispatch layer (gi_dispa.c's gidispatch_set_object_registry and
    // gidispatch_set_retained_registry): the library calls them as it creates and destroys
    // objects, and as it takes and gives back arrays the program lends it. An array is
    // passed as a boxed Ptr<byte> or Ptr<uint>, according to its typecode.

    /// <summary><c>gli_register_obj</c>.</summary>
    public Func<object, uint, DispatchRock>? GliRegisterObj;

    /// <summary><c>gli_unregister_obj</c>.</summary>
    public Action<object, uint, DispatchRock>? GliUnregisterObj;

    /// <summary><c>gli_register_arr</c>.</summary>
    public Func<object, uint, string, DispatchRock>? GliRegisterArr;

    /// <summary><c>gli_unregister_arr</c>.</summary>
    public Action<object, uint, string, DispatchRock>? GliUnregisterArr;

    public abstract void Exit();
    public abstract void SetInterruptHandler(Action? func);
    public abstract void Tick();

    public abstract uint Gestalt(uint sel, uint val);
    public abstract uint GestaltExt(uint sel, uint val, Ptr<uint> arr, uint arrlen);

    public abstract byte CharToLower(byte ch);
    public abstract byte CharToUpper(byte ch);

    public abstract GlkWindow? WindowGetRoot();
    public abstract GlkWindow? WindowOpen(GlkWindow? split, uint method, uint size, uint wintype, uint rock);
    public abstract void WindowClose(GlkWindow? win, StreamResult? result);
    public abstract void WindowGetSize(GlkWindow? win, Ptr<uint> widthptr, Ptr<uint> heightptr);
    public abstract void WindowSetArrangement(GlkWindow? win, uint method, uint size, GlkWindow? keywin);
    public abstract void WindowGetArrangement(GlkWindow? win, Ptr<uint> methodptr, Ptr<uint> sizeptr, Ptr<GlkWindow?> keywinptr);
    public abstract GlkWindow? WindowIterate(GlkWindow? win, Ptr<uint> rockptr);
    public abstract uint WindowGetRock(GlkWindow? win);
    public abstract uint WindowGetType(GlkWindow? win);
    public abstract GlkWindow? WindowGetParent(GlkWindow? win);
    public abstract GlkWindow? WindowGetSibling(GlkWindow? win);
    public abstract void WindowClear(GlkWindow? win);
    public abstract void WindowMoveCursor(GlkWindow? win, uint xpos, uint ypos);
    public abstract GlkStream? WindowGetStream(GlkWindow? win);
    public abstract void WindowSetEchoStream(GlkWindow? win, GlkStream? str);
    public abstract GlkStream? WindowGetEchoStream(GlkWindow? win);
    public abstract void SetWindow(GlkWindow? win);

    public abstract GlkStream? StreamOpenFile(GlkFileRef? fileref, uint fmode, uint rock);
    public abstract GlkStream? StreamOpenMemory(Ptr<byte> buf, uint buflen, uint fmode, uint rock);
    public abstract void StreamClose(GlkStream? str, StreamResult? result);
    public abstract GlkStream? StreamIterate(GlkStream? str, Ptr<uint> rockptr);
    public abstract uint StreamGetRock(GlkStream? str);
    public abstract void StreamSetPosition(GlkStream? str, int pos, uint seekmode);
    public abstract uint StreamGetPosition(GlkStream? str);
    public abstract void StreamSetCurrent(GlkStream? str);
    public abstract GlkStream? StreamGetCurrent();

    public abstract void PutChar(byte ch);
    public abstract void PutCharStream(GlkStream? str, byte ch);
    public abstract void PutString(Ptr<byte> s);
    public abstract void PutStringStream(GlkStream? str, Ptr<byte> s);
    public abstract void PutBuffer(Ptr<byte> buf, uint len);
    public abstract void PutBufferStream(GlkStream? str, Ptr<byte> buf, uint len);
    public abstract void SetStyle(uint styl);
    public abstract void SetStyleStream(GlkStream? str, uint styl);

    public abstract int GetCharStream(GlkStream? str);
    public abstract uint GetLineStream(GlkStream? str, Ptr<byte> buf, uint len);
    public abstract uint GetBufferStream(GlkStream? str, Ptr<byte> buf, uint len);

    public abstract void StylehintSet(uint wintype, uint styl, uint hint, int val);
    public abstract void StylehintClear(uint wintype, uint styl, uint hint);
    public abstract uint StyleDistinguish(GlkWindow? win, uint styl1, uint styl2);
    public abstract uint StyleMeasure(GlkWindow? win, uint styl, uint hint, Ptr<uint> result);

    public abstract GlkFileRef? FilerefCreateTemp(uint usage, uint rock);
    public abstract GlkFileRef? FilerefCreateByName(uint usage, Ptr<byte> name, uint rock);
    public abstract GlkFileRef? FilerefCreateByPrompt(uint usage, uint fmode, uint rock);
    public abstract GlkFileRef? FilerefCreateFromFileref(uint usage, GlkFileRef? fref, uint rock);
    public abstract void FilerefDestroy(GlkFileRef? fref);
    public abstract GlkFileRef? FilerefIterate(GlkFileRef? fref, Ptr<uint> rockptr);
    public abstract uint FilerefGetRock(GlkFileRef? fref);
    public abstract void FilerefDeleteFile(GlkFileRef? fref);
    public abstract uint FilerefDoesFileExist(GlkFileRef? fref);

    public abstract void Select(GlkEvent? ev);
    public abstract void SelectPoll(GlkEvent? ev);

    public abstract void RequestTimerEvents(uint millisecs);

    public abstract void RequestLineEvent(GlkWindow? win, Ptr<byte> buf, uint maxlen, uint initlen);
    public abstract void RequestCharEvent(GlkWindow? win);
    public abstract void RequestMouseEvent(GlkWindow? win);

    public abstract void CancelLineEvent(GlkWindow? win, GlkEvent? ev);
    public abstract void CancelCharEvent(GlkWindow? win);
    public abstract void CancelMouseEvent(GlkWindow? win);

    public abstract void SetEchoLineEvent(GlkWindow? win, uint val);
    public abstract void SetTerminatorsLineEvent(GlkWindow? win, Ptr<uint> keycodes, uint count);

    public abstract uint BufferToLowerCaseUni(Ptr<uint> buf, uint len, uint numchars);
    public abstract uint BufferToUpperCaseUni(Ptr<uint> buf, uint len, uint numchars);
    public abstract uint BufferToTitleCaseUni(Ptr<uint> buf, uint len, uint numchars, uint lowerrest);

    public abstract void PutCharUni(uint ch);
    public abstract void PutStringUni(Ptr<uint> s);
    public abstract void PutBufferUni(Ptr<uint> buf, uint len);
    public abstract void PutCharStreamUni(GlkStream? str, uint ch);
    public abstract void PutStringStreamUni(GlkStream? str, Ptr<uint> s);
    public abstract void PutBufferStreamUni(GlkStream? str, Ptr<uint> buf, uint len);

    public abstract int GetCharStreamUni(GlkStream? str);
    public abstract uint GetBufferStreamUni(GlkStream? str, Ptr<uint> buf, uint len);
    public abstract uint GetLineStreamUni(GlkStream? str, Ptr<uint> buf, uint len);

    public abstract GlkStream? StreamOpenFileUni(GlkFileRef? fileref, uint fmode, uint rock);
    public abstract GlkStream? StreamOpenMemoryUni(Ptr<uint> buf, uint buflen, uint fmode, uint rock);

    public abstract void RequestCharEventUni(GlkWindow? win);
    public abstract void RequestLineEventUni(GlkWindow? win, Ptr<uint> buf, uint maxlen, uint initlen);

    public abstract uint BufferCanonDecomposeUni(Ptr<uint> buf, uint len, uint numchars);
    public abstract uint BufferCanonNormalizeUni(Ptr<uint> buf, uint len, uint numchars);

    public abstract uint ImageDraw(GlkWindow? win, uint image, int val1, int val2);
    public abstract uint ImageDrawScaled(GlkWindow? win, uint image, int val1, int val2, uint width, uint height);
    public abstract uint ImageGetInfo(uint image, Ptr<uint> width, Ptr<uint> height);

    public abstract void WindowFlowBreak(GlkWindow? win);
    public abstract void WindowEraseRect(GlkWindow? win, int left, int top, uint width, uint height);
    public abstract void WindowFillRect(GlkWindow? win, uint color, int left, int top, uint width, uint height);
    public abstract void WindowSetBackgroundColor(GlkWindow? win, uint color);

    public abstract GlkSoundChannel? SchannelCreate(uint rock);
    public abstract void SchannelDestroy(GlkSoundChannel? chan);
    public abstract GlkSoundChannel? SchannelIterate(GlkSoundChannel? chan, Ptr<uint> rockptr);
    public abstract uint SchannelGetRock(GlkSoundChannel? chan);
    public abstract uint SchannelPlay(GlkSoundChannel? chan, uint snd);
    public abstract uint SchannelPlayExt(GlkSoundChannel? chan, uint snd, uint repeats, uint notify);
    public abstract void SchannelStop(GlkSoundChannel? chan);
    public abstract void SchannelSetVolume(GlkSoundChannel? chan, uint vol);
    public abstract void SoundLoadHint(uint snd, uint flag);
    public abstract GlkSoundChannel? SchannelCreateExt(uint rock, uint volume);
    public abstract uint SchannelPlayMulti(Ptr<GlkSoundChannel?> chanarray, uint chancount, Ptr<uint> sndarray, uint soundcount, uint notify);
    public abstract void SchannelPause(GlkSoundChannel? chan);
    public abstract void SchannelUnpause(GlkSoundChannel? chan);
    public abstract void SchannelSetVolumeExt(GlkSoundChannel? chan, uint vol, uint duration, uint notify);

    public abstract void SetHyperlink(uint linkval);
    public abstract void SetHyperlinkStream(GlkStream? str, uint linkval);
    public abstract void RequestHyperlinkEvent(GlkWindow? win);
    public abstract void CancelHyperlinkEvent(GlkWindow? win);

    public abstract void CurrentTime(GlkTimeval? time);
    public abstract int CurrentSimpleTime(uint factor);
    public abstract void TimeToDateUtc(GlkTimeval? time, GlkDate? date);
    public abstract void TimeToDateLocal(GlkTimeval? time, GlkDate? date);
    public abstract void SimpleTimeToDateUtc(int time, uint factor, GlkDate? date);
    public abstract void SimpleTimeToDateLocal(int time, uint factor, GlkDate? date);
    public abstract void DateToTimeUtc(GlkDate? date, GlkTimeval? time);
    public abstract void DateToTimeLocal(GlkDate? date, GlkTimeval? time);
    public abstract int DateToSimpleTimeUtc(GlkDate? date, uint factor);
    public abstract int DateToSimpleTimeLocal(GlkDate? date, uint factor);

    public abstract GlkStream? StreamOpenResource(uint filenum, uint rock);
    public abstract GlkStream? StreamOpenResourceUni(uint filenum, uint rock);

    // gi_blorb.h: the library's resource map, which the program sets from its game file.

    /// <summary><c>giblorb_set_resource_map</c>: a <c>giblorb_err_t</c>.</summary>
    public abstract uint GiblorbSetResourceMap(GlkStream? file);

    /// <summary><c>giblorb_get_resource_map</c>.</summary>
    public abstract Dispatch.GiblorbMap? GiblorbGetResourceMap();

    // glkstart.h: the Unix startup interface, used only by a program's startup code.

    /// <summary><c>glkunix_set_base_file</c>.</summary>
    public abstract void GlkunixSetBaseFile(Ptr<byte> filename);

    /// <summary><c>glkunix_stream_open_pathname_gen</c>.</summary>
    public abstract GlkStream? GlkunixStreamOpenPathnameGen(Ptr<byte> pathname, uint writemode, uint textmode, uint rock);

    /// <summary><c>glkunix_stream_open_pathname</c>.</summary>
    public abstract GlkStream? GlkunixStreamOpenPathname(Ptr<byte> pathname, uint textmode, uint rock);
}
#pragma warning restore CA1707
