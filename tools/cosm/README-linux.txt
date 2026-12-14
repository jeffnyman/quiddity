Cosm for Linux

Cosm is Quiddity's IDE for Inform 7: it edits a story's source, builds and releases it,
shows its Index and the manuals, plays it, and keeps its Skein, Transcript and tests.
See https://github.com/jeffnyman/quiddity.

On Debian, Ubuntu, and the distributions made from them, the .deb package is the easier
way: it installs Cosm and what it needs with apt. This archive is for any other
distribution. Cosm runs from this folder as it is:

  ./cosm [Story.inform]

What it needs, from your distribution's packages:

  - WebKitGTK 4.1 (or 4.0) and GTK 3, which show the Index, the manuals and the story.
  - GStreamer, with its "good", "bad" and libav plugins, which play a story's sounds,
    and its PulseAudio plugin, without which nothing is heard where sound goes through
    PulseAudio or PipeWire.
  - X11 (or XWayland) and fontconfig.

To put Cosm in your desktop's menus, edit Exec= in cosm.desktop to give this folder's
path to cosm, then:

  cp cosm.desktop ~/.local/share/applications/
  cp cosm.png ~/.local/share/icons/

Cosm is licensed under the Artistic License 2.0 (LICENSE); see NOTICE for attribution,
and CHANGES-FROM-UPSTREAM.md for how Quiddity differs from Inform.
