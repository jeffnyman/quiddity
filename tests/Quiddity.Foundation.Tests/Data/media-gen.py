#!/usr/bin/env python3
"""Builds the media test files in Data/media for BinaryFilesTests and binary-files-probe.c.

Usage: media-gen.py SAMPLES OUT, where SAMPLES is intest's Workspace/Samples folder
(from the intest checkout described in tests/GoldenMaster/README.md). Small samples
are copied; the large AIFF and Ogg samples are cut down to the parts upstream reads.
Everything else is synthetic, built to reach the edge cases of upstream's readers.
"""
import os
import struct
import sys

samples, out = sys.argv[1], sys.argv[2]
os.makedirs(out, exist_ok=True)


def put(name, data):
    with open(os.path.join(out, name), "wb") as f:
        f.write(data)


def sample(name):
    with open(os.path.join(samples, name), "rb") as f:
        return f.read()


# Real files, copied or cut down
put("Shuttle.jpg", sample("Shuttle.jpg"))
put("Triangle.png", sample("Triangle.png"))
put("Passacaglia.mid", sample("Passacaglia.mid"))
put("Powermac-head.aiff", sample("Powermac.aiff")[:4096])
ogg = sample("Bach.ogg")
put("Bach-cut.ogg", ogg[:4096] + ogg[-6000:])

# PNG
ihdr = b"\x89PNG\r\n\x1a\n" + struct.pack(">I", 13) + b"IHDR" + struct.pack(">II", 640, 480)
put("png-good.png", ihdr + b"\x08\x02\x00\x00\x00")
put("png-bad-sig.png", b"\x89PNX\r\n\x1a\n" + ihdr[8:])
put("png-not-ihdr.png", ihdr[:12] + b"IDAT" + ihdr[16:])
put("png-short.png", ihdr[:20])
put("empty.bin", b"")


# JPEG
def seg(marker, payload):
    return bytes([0xFF, marker]) + struct.pack(">H", len(payload) + 2) + payload


sof = lambda m, h, w: seg(m, bytes([8]) + struct.pack(">HH", h, w) + b"\x03\x01\x22\x00")
put("jpeg-baseline.jpg", b"\xFF\xD8" + seg(0xE0, b"JFIF\x00\x01\x01" + b"\x00" * 7) + sof(0xC0, 100, 200) + b"\xFF\xD9")
put("jpeg-progressive-padded.jpg", b"\xFF\xD8" + seg(0xE1, b"Exif" + b"\x00" * 30) + b"\xFF\xFF\xFF" + sof(0xC2, 7, 9))
put("jpeg-no-sof.jpg", b"\xFF\xD8" + seg(0xE0, b"JFIF\x00") + seg(0xDB, b"\x00" * 65) + b"\xFF\xD9")
put("jpeg-c4-not-sof.jpg", b"\xFF\xD8" + seg(0xC4, b"\x00" * 20) + sof(0xCF, 1, 2))
put("jpeg-short-length.jpg", b"\xFF\xD8\xFF\xE0\x00\x01" + sof(0xC0, 5, 5))
put("jpeg-garbage-first.jpg", b"\xFF\xD8\x12\x34" + sof(0xC1, 33, 44))
put("jpeg-bad-sig.jpg", b"\xFF\xD9" + sof(0xC0, 1, 1))
put("jpeg-truncated-sof.jpg", b"\xFF\xD8" + sof(0xC0, 100, 200)[:7])


# AIFF
def float80(rate):
    # An 80-bit extended float holding an integer sample rate
    exp = 16383 + rate.bit_length() - 1
    mant = rate << (64 - rate.bit_length())
    return struct.pack(">HQ", exp, mant)


def comm(channels, frames, size, rate_bytes, length=18):
    return b"COMM" + struct.pack(">I", length) + struct.pack(">HIH", channels, frames, size) + rate_bytes


def aiff(*chunks):
    body = b"AIFF" + b"".join(chunks)
    return b"FORM" + struct.pack(">I", len(body)) + body


put("aiff-simple.aiff", aiff(comm(2, 44100 * 3, 16, float80(44100))))
put("aiff-mono-odd.aiff", aiff(comm(1, 12345, 8, float80(22050))))
put("aiff-rounding.aiff", aiff(comm(1, 1000, 8, b"\x40\x0D" + struct.pack(">IIx", 0xAC448000, 0)[:8])))
put("aiff-other-chunk-first.aiff", aiff(b"NAME" + struct.pack(">I", 6) + b"Sample", comm(2, 8000, 16, float80(8000))))
put("aiff-comm-short.aiff", aiff(comm(2, 8000, 16, float80(8000), length=17)))
put("aiff-zero-rate.aiff", aiff(comm(2, 8000, 16, b"\x00" * 10)))
put("aiff-exp30.aiff", aiff(comm(1, 100, 8, b"\x40\x1E" + struct.pack(">I", 3000) + b"\x00" * 4)))
put("aiff-no-comm.aiff", aiff(b"SSND" + struct.pack(">I", 4) + b"\x00" * 4))
put("aiff-not-aiff.aiff", b"FORM" + struct.pack(">I", 4) + b"AIFC")


# Ogg Vorbis
def ogg_page(granule, payload, version=0):
    segs = []
    n = len(payload)
    while n >= 255:
        segs.append(255)
        n -= 255
    segs.append(n)
    return (b"OggS" + bytes([version, 0]) + struct.pack("<Q", granule) + struct.pack("<III", 1, 0, 0)
            + bytes([len(segs)]) + bytes(segs) + payload)


def vorbis_id(channels, rate, nominal):
    return b"\x01vorbis" + struct.pack("<IBIiii", 0, channels, rate, 0, nominal, 0) + b"\xB8\x01"


head = ogg_page(0, vorbis_id(2, 44100, 128000))
put("ogg-small.ogg", head + ogg_page(44100 * 5 + 2205, b"\x00" * 40))
put("ogg-large.ogg", head + b"\x00" * 9000 + ogg_page(48000 * 61, b"\x00" * 100) + b"\x00" * 1000)
put("ogg-no-final-page.ogg", head + b"\x00" * 9000)
put("ogg-bad-version.ogg", ogg_page(0, vorbis_id(1, 8000, 64000), version=1))
put("ogg-not-vorbis.ogg", ogg_page(0, b"\x01theora" + b"\x00" * 30))
put("ogg-zero-bitrate.ogg", ogg_page(0, vorbis_id(1, 8000, 0)) + ogg_page(16000, b"\x00"))
# A final page whose granule is past the end of the file
put("ogg-truncated-final.ogg", head + ogg_page(100, b"")[:10])

# The search for the last page reads overlapping 256-byte blocks without clearing its
# buffer, and looks up to three bytes past what was read: so a file ending in "Ogg",
# where the stale byte after the final short block is "S", fools it.
stale = bytearray(head + ogg_page(12345, b"\x00" * 10) + b"\x00" * 400)
length = len(stale) + 3
seek = 0
positions = []
while seek < length:
    positions.append(seek)
    seek += 252
last, previous = positions[-1], positions[-2]
to_read = length - last
stale_offset = previous + to_read  # the file offset whose byte sits at buffer[to_read]
stale[stale_offset] = ord("S")
put("ogg-stale-buffer.ogg", bytes(stale) + b"Ogg")


# MIDI
def vlq(n):
    out = [n & 0x7F]
    n >>= 7
    while n:
        out.append(0x80 | (n & 0x7F))
        n >>= 7
    return bytes(reversed(out))


def mthd(fmt, tracks, division, extra=b""):
    body = struct.pack(">HHH", fmt, tracks, division) + extra
    return b"MThd" + struct.pack(">I", len(body)) + body


def mtrk(events):
    return b"MTrk" + struct.pack(">I", len(events)) + events


meta = lambda kind, data: b"\x00\xFF" + bytes([kind]) + vlq(len(data)) + data
track1 = meta(0x03, b"Melody") + meta(0x01, b"x" * 256) + meta(0x51, b"\x07\xA1\x20") + b"\x00\xF0" + vlq(3) + b"\x7E\x7F\xF7" + b"\x00\x90\x40\x40" + b"\x60\x80\x40\x00" + meta(0x2F, b"")
put("midi-type1.mid", mthd(1, 2, 480) + mtrk(track1) + b"XFIR" + struct.pack(">I", 4) + b"junk" + mtrk(b"\x00\x90\x40\x40"))
# Upstream reads on past the end of a track whose time-zero events run to its end
put("midi-reads-past-track.mid", mthd(1, 2, 480) + mtrk(track1) + mtrk(meta(0x2F, b"")))
put("midi-smpte-extra-header.mid", mthd(0, 1, 0xE728, b"\x00\x00") + mtrk(b"\x83\x60\x90\x40\x40"))
riff_body = b"RMID" + mthd(0, 1, 96) + mtrk(meta(0x04, b"Piano") + b"\x10\x90\x40\x40")
put("midi-riff.mid", b"RIFF" + struct.pack("<I", len(riff_body)) + riff_body)
put("midi-short-header.mid", b"MThd" + struct.pack(">I", 4) + b"\x00\x00\x00\x01")
put("midi-truncated-text.mid", mthd(0, 1, 96) + b"MTrk" + struct.pack(">I", 50) + b"\x00\xFF\x01\x20abc")
put("midi-truncated-chunk-header.mid", mthd(0, 1, 96) + mtrk(meta(0x2F, b"")) + b"MTr")
put("midi-not-midi.mid", b"MThx" + b"\x00" * 20)
