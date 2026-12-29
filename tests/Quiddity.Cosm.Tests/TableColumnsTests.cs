using Quiddity.Cosm;

namespace Quiddity.Cosm.Tests;

/// <summary>Inform 7 tables' columns, lined up as each is as wide as its widest cell.</summary>
public sealed class TableColumnsTests
{
    [Theory]
    [InlineData("Table of Fish", true)]
    [InlineData("table 2 - Fish", true)]
    [InlineData("Table of Fish (continued)", true)]
    [InlineData("The table is a supporter.", false)]
    [InlineData("Tables are fun.", false)]
    public void ATableBeginsWithTheWordTable(string line, bool begins) =>
        Assert.Equal(begins, TableColumns.BeginsTable(line));

    [Fact]
    public void ARunOfTabsSeparatesTwoCells() =>
        Assert.Equal(["cod", "12", "\"Salty.\""], TableColumns.Cells("cod\t\t12\t \t\"Salty.\""));

    [Fact]
    public void SpacesBeforeATabBelongToTheCell() =>
        Assert.Equal(["cod  ", "12"], TableColumns.Cells("cod  \t12"));

    [Fact]
    public void AColumnIsAsWideAsItsWidestCellThatATabFollows()
    {
        var rows = new[] { "name\tweight\tnote", "halibut\t3", "cod\t12\ta very long note" }
            .Select(TableColumns.Cells);
        // Measured in characters; the last cell of each row lines nothing up, so isn't counted
        Assert.Equal([7.0, 6.0], TableColumns.Widths(rows, cell => cell.Length));
    }
}
