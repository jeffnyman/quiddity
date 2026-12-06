// Ported from CheapGlk 1.0.6: cgschan.c
// Copyright (c) 1998-2016 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Ephemeris.Glk;

namespace Quiddity.Ephemeris.CheapGlk;

// The whole sound-channel situation is very simple for us; we don't support it.

public sealed partial class CheapGlk
{
    public override GlkSoundChannel? SchannelCreate(uint rock) => null;

    public override void SchannelDestroy(GlkSoundChannel? chan)
    {
    }

    public override GlkSoundChannel? SchannelIterate(GlkSoundChannel? chan, Ptr<uint> rockptr)
    {
        if (!rockptr.IsNull)
            rockptr.Value = 0;
        return null;
    }

    public override uint SchannelGetRock(GlkSoundChannel? chan)
    {
        GliStrictWarning("schannel_get_rock: invalid id.");
        return 0;
    }

    public override uint SchannelPlay(GlkSoundChannel? chan, uint snd)
    {
        GliStrictWarning("schannel_play: invalid id.");
        return 0;
    }

    public override uint SchannelPlayExt(GlkSoundChannel? chan, uint snd, uint repeats, uint notify)
    {
        GliStrictWarning("schannel_play_ext: invalid id.");
        return 0;
    }

    public override void SchannelStop(GlkSoundChannel? chan)
    {
        GliStrictWarning("schannel_stop: invalid id.");
    }

    public override void SchannelSetVolume(GlkSoundChannel? chan, uint vol)
    {
        GliStrictWarning("schannel_set_volume: invalid id.");
    }

    public override void SoundLoadHint(uint snd, uint flag)
    {
        GliStrictWarning("schannel_sound_load_hint: invalid id.");
    }

    public override GlkSoundChannel? SchannelCreateExt(uint rock, uint volume) => null;

    public override uint SchannelPlayMulti(Ptr<GlkSoundChannel?> chanarray, uint chancount, Ptr<uint> sndarray, uint soundcount, uint notify)
    {
        if (chancount != soundcount)
            GliStrictWarning("schannel_play_multi: channel count does not match sound count.");
        return 0;
    }

    public override void SchannelPause(GlkSoundChannel? chan)
    {
        GliStrictWarning("schannel_pause: invalid id.");
    }

    public override void SchannelUnpause(GlkSoundChannel? chan)
    {
        GliStrictWarning("schannel_unpause: invalid id.");
    }

    public override void SchannelSetVolumeExt(GlkSoundChannel? chan, uint vol, uint duration, uint notify)
    {
        GliStrictWarning("schannel_set_volume_ext: invalid id.");
    }
}
