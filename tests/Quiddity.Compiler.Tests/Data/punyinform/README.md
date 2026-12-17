# PunyInform's tests

PunyInform's own test programs (`tests/NAME.inf`, with the commands each is played with,
`tests/NAME.cmd`) and its library (`lib`), both from PunyInform's release v6_9
(github.com/johanberntsson/PunyInform, commit a2d0178), unmodified. PunyInform is
copyright (c) 2019 Fredrik Ramsberg and Johan Berntsson, under the MIT License (`LICENSE`).

`recorded/NAME.zV.txt` is what the reference build's Inform 6 and its test interpreter,
dumb-frotz, made of each program compiled for version V (3 or 5), recorded by
`tools/ephemeris/capture-punyinform.sh`. `PunyInformCases` compiles and plays them with
Quiddity's Inform 6 and Ephemeris, and compares.

The library here stays at v6_9 when the weekly job brings a newer release into
`upstream/inform6-libraries`, since a new library makes new story files. To move these
tests to a new release, copy its `lib/*.h` and `tests/*.inf` and `tests/*.cmd` here and
record them again.
