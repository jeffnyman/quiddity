// Derived from Rezrov: src/Rezrov.Glulx/Glk/GlkLibrary.Sound.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

using Quiddity.Ephemeris.Dispatch;
using static Quiddity.Ephemeris.Glk.GlkConst;

namespace Quiddity.Ephemeris.Glk;

/// <summary>
/// A sound channel: a place one sound plays at a time, with a volume and a pause of its own.
/// The host makes the noise; the library keeps the channel's state.
/// </summary>
internal sealed class LibrarySoundChannel(int id, uint rock, uint volume) : GlkSoundChannel
{
    /// <summary>Full volume.</summary>
    public const uint FullVolume = 0x10000;

    /// <summary>The id the host knows the channel by.</summary>
    public int Id { get; } = id;

    public uint Rock { get; } = rock;

    /// <summary>The volume, or the one a change under way is heading for.</summary>
    public uint Volume { get; set; } = volume;

    public bool Paused { get; set; }

    /// <summary>The resource number of the sound playing, or null when nothing is.</summary>
    public uint? Playing { get; set; }

    /// <summary>The notify value of the sound playing, zero for no event wanted.</summary>
    public uint Notify { get; set; }

    /// <summary>The notify value of the volume change under way, zero for no event wanted.</summary>
    public uint VolumeNotify { get; set; }
}

/// <summary>
/// The sound channels: creating and destroying them, playing on them, and the events the
/// ends of sounds and of volume changes become.
/// </summary>
/// <remarks>
/// The host reports the end of a sound or a volume change from a wait, and the library turns
/// it into the event the story asked for, if it still belongs to the channel's current sound
/// or change: a sound that was stopped or replaced, or on a channel since destroyed, gives no
/// event, and neither does a volume change that another interrupted.
/// </remarks>
public sealed partial class GlkLibrary
{
    private readonly List<LibrarySoundChannel> channels = [];
    private int nextChannelId = 1;

    private LibrarySoundChannel? LiveChannel(GlkSoundChannel? chan, string function)
    {
        if (chan is LibrarySoundChannel channel && channels.Contains(channel))
            return channel;
        Warn(function + ": invalid id.");
        return null;
    }

    public override GlkSoundChannel? SchannelCreate(uint rock) => SchannelCreateExt(rock, LibrarySoundChannel.FullVolume);

    /// <summary>A channel at a volume, or null where no sound can be played, as gestalt_Sound has said.</summary>
    public override GlkSoundChannel? SchannelCreateExt(uint rock, uint volume)
    {
        if (!host.CanPlaySounds)
            return null;

        var channel = new LibrarySoundChannel(nextChannelId++, rock, volume);
        channels.Add(channel);
        Register(channel, GiDispatch.gidisp_Class_Schannel);
        Host.ChannelCreated(channel.Id, volume);
        return channel;
    }

    /// <summary>Destroys a channel, stopping its sound with no event.</summary>
    public override void SchannelDestroy(GlkSoundChannel? chan)
    {
        if (LiveChannel(chan, "schannel_destroy") is not { } channel)
            return;
        channel.Playing = null;
        Unregister(channel, GiDispatch.gidisp_Class_Schannel);
        channels.Remove(channel);
        Host.ChannelDestroyed(channel.Id);
    }

    public override GlkSoundChannel? SchannelIterate(GlkSoundChannel? chan, Ptr<uint> rockptr) =>
        Iterate(channels, chan as LibrarySoundChannel, rockptr, c => c.Rock, "schannel_iterate");

    public override uint SchannelGetRock(GlkSoundChannel? chan) => LiveChannel(chan, "schannel_get_rock")?.Rock ?? 0;

    public override uint SchannelPlay(GlkSoundChannel? chan, uint snd) => SchannelPlayExt(chan, snd, 1, 0);

    public override uint SchannelPlayExt(GlkSoundChannel? chan, uint snd, uint repeats, uint notify) =>
        LiveChannel(chan, "schannel_play_ext") is { } channel && Play(channel, snd, repeats, notify) ? 1u : 0u;

    /// <summary>
    /// Plays a sound on a channel. Whatever was playing stops first, with no event, even when
    /// there is no new sound to play; and asking for no repeats at all succeeds at once.
    /// </summary>
    private bool Play(LibrarySoundChannel channel, uint snd, uint repeats, uint notify)
    {
        Stop(channel);
        if (repeats == 0)
            return true;

        if (LoadResource(GiBlorb.giblorb_ID_Snd, snd) is not { } sound)
            return false;
        if (!Host.PlaySound(channel.Id, sound, repeats, notify != 0))
            return false;

        channel.Playing = snd;
        channel.Notify = notify;
        return true;
    }

    private void Stop(LibrarySoundChannel channel)
    {
        if (channel.Playing is null)
            return;
        channel.Playing = null;
        channel.Notify = 0;
        Host.StopSound(channel.Id);
    }

    /// <summary>Starts a sound on each of several channels, once each, with one notify value for all.</summary>
    public override uint SchannelPlayMulti(Ptr<GlkSoundChannel?> chanarray, uint chancount, Ptr<uint> sndarray, uint soundcount, uint notify)
    {
        if (chancount != soundcount)
            Warn("schannel_play_multi: channel count does not match sound count.");

        uint started = 0;
        for (var i = 0; i < Math.Min(chancount, soundcount); i++)
        {
            if (LiveChannel(chanarray[i], "schannel_play_multi") is { } channel && Play(channel, sndarray[i], 1, notify))
                started++;
        }

        return started;
    }

    public override void SchannelStop(GlkSoundChannel? chan)
    {
        if (LiveChannel(chan, "schannel_stop") is { } channel)
            Stop(channel);
    }

    public override void SchannelPause(GlkSoundChannel? chan)
    {
        if (LiveChannel(chan, "schannel_pause") is not { Paused: false } channel)
            return;
        channel.Paused = true;
        Host.PauseSound(channel.Id, true);
    }

    public override void SchannelUnpause(GlkSoundChannel? chan)
    {
        if (LiveChannel(chan, "schannel_unpause") is not { Paused: true } channel)
            return;
        channel.Paused = false;
        Host.PauseSound(channel.Id, false);
    }

    public override void SchannelSetVolume(GlkSoundChannel? chan, uint vol) => SchannelSetVolumeExt(chan, vol, 0, 0);

    /// <summary>
    /// Changes a channel's volume, at once or over a duration. One change at a time: a new one
    /// interrupts the last, whose event then never comes. A change made at once has completed,
    /// and its event, if one was asked for, is ready at once.
    /// </summary>
    public override void SchannelSetVolumeExt(GlkSoundChannel? chan, uint vol, uint duration, uint notify)
    {
        if (LiveChannel(chan, "schannel_set_volume_ext") is not { } channel)
            return;

        channel.Volume = vol;
        channel.VolumeNotify = 0;
        Host.SetVolume(channel.Id, vol, duration, duration != 0 && notify != 0);
        if (duration == 0)
        {
            if (notify != 0)
                readyEvents.Enqueue((evtype_VolumeNotify, 0, notify));
        }
        else
        {
            channel.VolumeNotify = notify;
        }
    }

    public override void SoundLoadHint(uint snd, uint flag)
    {
        if (host.CanPlaySounds && LoadResource(GiBlorb.giblorb_ID_Snd, snd) is { } sound)
            Host.SoundLoadHint(sound, flag != 0);
    }

    /// <summary>
    /// The host's report that a channel's sound ended by itself: the channel is idle, and the
    /// story hears of it if it asked to.
    /// </summary>
    private bool SoundEnded(int channelId, GlkEvent ev)
    {
        if (channels.Find(c => c.Id == channelId) is not { Playing: { } sound } channel)
            return false;
        var notify = channel.Notify;
        channel.Playing = null;
        channel.Notify = 0;
        if (notify == 0)
            return false;
        SetEvent(ev, evtype_SoundNotify, null, sound, notify);
        return true;
    }

    /// <summary>The host's report that a channel's volume change completed.</summary>
    private bool VolumeChanged(int channelId, GlkEvent ev)
    {
        if (channels.Find(c => c.Id == channelId) is not { VolumeNotify: not 0 } channel)
            return false;
        var notify = channel.VolumeNotify;
        channel.VolumeNotify = 0;
        SetEvent(ev, evtype_VolumeNotify, null, 0, notify);
        return true;
    }
}
