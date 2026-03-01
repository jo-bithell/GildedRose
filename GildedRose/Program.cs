using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;

namespace GildedRoseKata;

public class Program
{
    private static readonly int _defaultDays = 2;
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter the number of days to forecast:");

        string input = Console.ReadLine();

        if (int.TryParse(input, out int days))
        {
            Console.WriteLine($"Forecasting for {days} days.");
        }
        else
        {
            Console.WriteLine($"Invalid input. Defaulting to {_defaultDays} days.");
        }

        GildedRoseService gildedRoseService = new GildedRoseService(days, _items);
        gildedRoseService.Run();
    }

    private readonly static List<Item> _items = new List<Item>
    {
        new Item { Name = "+5 Dexterity Vest", SellIn = 10, Quality = 20},
        new Item { Name = "Aged Brie", SellIn = 2, Quality = 0},
        new Item { Name = "Elixir of the Mongoose", SellIn = 5, Quality = 7},
        new Item { Name = "Sulfuras, Hand of Ragnaros", SellIn = 0, Quality = 80},
        new Item { Name = "Sulfuras, Hand of Ragnaros", SellIn = -1, Quality = 80},
        new Item
        {
            Name = "Backstage passes to a TAFKAL80ETC concert",
            SellIn = 15,
            Quality = 20
        },
        new Item
        {
            Name = "Backstage passes to a TAFKAL80ETC concert",
            SellIn = 10,
            Quality = 49
        },
        new Item
        {
            Name = "Backstage passes to a TAFKAL80ETC concert",
            SellIn = 5,
            Quality = 49
        },
        new Item { Name = "Conjured Mana Cake", SellIn = 3, Quality = 6}
    };
}