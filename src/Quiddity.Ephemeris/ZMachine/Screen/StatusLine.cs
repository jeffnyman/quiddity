// Quiddity's own: not ported from Rezrov. See CHANGES-FROM-UPSTREAM.md.

using System.Globalization;

namespace Quiddity.Ephemeris.ZMachine.Screen;

/// <summary>
/// What the Version 3 status line shows: [zm 8.2.2] the short name of the
/// object in the first global, and [zm 8.2.3] the second and third
/// globals, either score and turns or hours and minutes.
/// </summary>
/// <param name="Location">The location's short name.</param>
/// <param name="IsTime">
/// [zm 8.2.3.2] Whether bit 1 of Flags 1 makes this a time game.
/// </param>
/// <param name="First">The second global: the score, or the hours.</param>
/// <param name="Second">The third global: the turns, or the minutes.</param>
public readonly record struct StatusLine(string Location, bool IsTime, ushort First, ushort Second)
{
    /// <summary>
    /// The width from which the line has room for "Score:" and
    /// "Moves:" in full; below it they are shortened to "S:" and "M:".
    /// </summary>
    public const int ShortBelow = 55;

    /// <summary>
    /// The line laid out to a width as the test interpreter upstream's
    /// recipe uses lays it out: the name from the second column, and
    /// the right-hand text from a column counted back from the right.
    /// </summary>
    /// <remarks>
    /// Found by experiment (see docs/ephemeris/terminal-output.md): from
    /// a width of 55, "Score: N" padded to 16 then "Moves: N", 30
    /// columns from the right, or "Time: H:MM am", 20 from the right;
    /// below that, "S: N" padded to 7 then "M: N", or the time, both 15
    /// from the right. Hours are on a twelve-hour clock, from 12 am, and
    /// are taken as unsigned; everything else is signed. A name that
    /// would reach the right-hand text is cut short, which the test
    /// interpreter does not do (it stops responding), so no recording
    /// shows it.
    /// </remarks>
    /// <param name="width">The width in characters.</param>
    /// <returns>The line, exactly <paramref name="width"/> characters.</returns>
    public string Layout(int width)
    {
        var line = new char[Math.Max(width, 0)];
        Array.Fill(line, ' ');

        var wide = width >= ShortBelow;
        var right = IsTime ? Clock() : Score(wide);
        var start = width - (IsTime ? (wide ? 20 : 15) : (wide ? 30 : 15));
        start = Math.Max(start, 0);

        var name = Location.Length > start - 1 ? Location[..Math.Max(start - 1, 0)] : Location;
        name.CopyTo(0, line, Math.Min(1, line.Length), Math.Min(name.Length, Math.Max(line.Length - 1, 0)));
        for (var i = 0; i < right.Length && start + i < line.Length; i++)
        {
            line[start + i] = right[i];
        }

        return new string(line);
    }

    private string Score(bool wide)
    {
        var score = ((short)First).ToString(CultureInfo.InvariantCulture);
        var turns = ((short)Second).ToString(CultureInfo.InvariantCulture);
        return wide ? $"Score: {score,-9}Moves: {turns}" : $"S: {score,-4}M: {turns}";
    }

    private string Clock()
    {
        var hours = First % 12 == 0 ? 12 : First % 12;
        var minutes = (short)Second;

        // C's %02d: a leading zero for 0 to 9, and a negative number as it is.
        var shownMinutes = minutes is >= 0 and < 10
            ? "0" + minutes.ToString(CultureInfo.InvariantCulture)
            : minutes.ToString(CultureInfo.InvariantCulture);
        var meridian = First >= 12 ? "pm" : "am";
        return $"Time: {hours.ToString(CultureInfo.InvariantCulture),2}:{shownMinutes} {meridian}";
    }
}
