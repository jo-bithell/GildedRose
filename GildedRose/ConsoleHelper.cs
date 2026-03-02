using Spectre.Console;
using System.Collections.Generic;

namespace GildedRoseKata
{
    internal static class ConsoleHelper
    {
        internal static Table SetUpConsoleTable(List<Item> items)
        {
            var table = new Table();
            table.Border = TableBorder.Rounded;
            table.ShowRowSeparators = true;

            table.AddColumn("Day");

            foreach (var item in items)
            {
                table.AddColumn(item.Name);
            }

            return table;
        }

        internal static List<string> GetRow(int day)
        {
            return new List<string> { $"{day + 1}" };
        }

        internal static void AddItemInfoToRow(Item item, List<string> row)
        {
            row.Add($"Q:{item.Quality}\nS:{item.SellIn}");
        }

        internal static void AddRowToTable(Table table, List<string> row)
        {
            table.AddRow(row.ToArray());
        }
    }
}
