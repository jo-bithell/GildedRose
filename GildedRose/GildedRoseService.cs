using GildedRoseKata.Models;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GildedRoseKata;

public class GildedRoseService
{
    private readonly static Dictionary<string, List<ItemRule>> _specialItemRulesLookup = new Dictionary<string, List<ItemRule>>
    {
        { "Aged Brie", new List<ItemRule>
            { new ItemRule(x => true, x => x + 1) } },

        { "Backstage passes", new List<ItemRule> {
            new ItemRule(x => x >= 8, x => x + 1),
            new ItemRule(x => x <= 7 && x >= 3, x => x + 3),
            new ItemRule(x => x <= 2 && x >= 1,  x => x + 4),
            new ItemRule(x => x <= 0, x => 0, CalculationType.Multiplicative, GrowthFunctionLevel.TotalValue)}
        },

        { "Sulfuras", new List<ItemRule> {
            { new ItemRule(x => true, x => x) },
            { new ItemRule(x => true, x => 0, CalculationType.Multiplicative, GrowthFunctionLevel.Increment, RuleType.SellIn)} }
        }
    };

    private readonly static Dictionary<string, List<ItemRule>> _attributeRulesLookup = new Dictionary<string, List<ItemRule>>
    {
        { "Conjured", new List<ItemRule> {
            { new ItemRule(x => true, x => 2 * x, CalculationType.Multiplicative) } }
        }
    };

    private readonly static int _maxQuality = 40;

    private readonly static List<ItemRule> _defaultQualityRules = new List<ItemRule> {
        new ItemRule(x => x > 0, x => x - 1 ),
        new ItemRule(x => x < 0, x => x - 2 )
    };
    private readonly static List<ItemRule> _defaultSellInRules = new List<ItemRule> {
        new ItemRule(x => true, x => x - 1, CalculationType.Additive, GrowthFunctionLevel.Increment, RuleType.SellIn )
    };

    private readonly int _days;
    private readonly List<Item> _items;

    public GildedRoseService(int days, List<Item> items)
    {
        _days = days;
        _items = items;
    }

    public void Run()
    {
        var table = SetUpTable();

        for (var day = 0; day < _days; day++)
        {
            var row = new List<string> { ( day + 1 ).ToString() };

            foreach (var item in _items)
            {
                item.Quality = GetQuality(item);
                item.SellIn = GetSellIn(item);

                row.Add($"Q:{item.Quality}\nS:{item.SellIn}");
            }

            table.AddRow(row.ToArray());
        }

        AnsiConsole.Write(table);
    }

    private Table SetUpTable()
    {
        var table = new Table();
        table.Border = TableBorder.Rounded;
        table.ShowRowSeparators = true;

        table.AddColumn("Day");

        foreach (var item in _items)
        {
            table.AddColumn(item.Name);
        }

        return table;
    }

    private int GetQuality(Item item)
    {
        var rules = GetRulesForValueType(item, RuleType.Quality);
        var quality = ApplyRulesToValue(item.Quality, rules);
        return ApplyQualityConstraints(_maxQuality, quality);
    }

    private int GetSellIn(Item item)
    {
        var rules = GetRulesForValueType(item, RuleType.SellIn);
        var sellIn = ApplyRulesToValue(item.SellIn, rules);
        return sellIn;
    }

    private List<ItemRule> GetRulesForValueType(Item item, RuleType ruleType)
    {
        var rules = GetRulesForItem(item.Name, ruleType);
        var applicableRules = GetApplicableRules(item.SellIn, rules, ruleType);
        return applicableRules;
    }

    private int ApplyRulesToValue(int value, List<ItemRule> qualityRules)
    {
        int increment = 0;
        increment = ApplyGrowthFunctions(qualityRules.Where(o => o.GrowthFunctionLevel == GrowthFunctionLevel.Increment).ToList(), increment);
        value = ApplyGrowthFunctions(qualityRules.Where(o => o.GrowthFunctionLevel == GrowthFunctionLevel.TotalValue).ToList(), value);

        return value + increment;
    }

    private List<ItemRule> GetRulesForItem(string itemName, RuleType ruleType)
    {
        var itemRules = new List<ItemRule>();
        var specialItemRules = GetSpecialRules(itemName);

        if (HasSpecialRulesForValueType(specialItemRules, ruleType))
            AddSpecialItemRules(itemRules, specialItemRules, ruleType);
        else
            AddDefaultRules(itemName, itemRules, ruleType);

        return itemRules;
    }

    private List<ItemRule> GetAttributeRules(string itemName)
    {
        return _attributeRulesLookup
            .Where(kvp => itemName.Contains(kvp.Key))
            .SelectMany(kvp => kvp.Value)
            .ToList();
    }

    private List<KeyValuePair<string, List<ItemRule>>> GetSpecialRules(string itemName)
    {
        return _specialItemRulesLookup.Where(kvp => itemName.Contains(kvp.Key)).ToList();
    }

    private bool HasSpecialRulesForValueType(List<KeyValuePair<string, List<ItemRule>>> specialItemRules, RuleType ruleType)
    {
        return specialItemRules.Any(kvp => kvp.Value.Any(rule => rule.ValueType == ruleType));
    }

    private void AddSpecialItemRules(List<ItemRule> itemRules, List<KeyValuePair<string, List<ItemRule>>> specialItemRules, RuleType ruleType)
    {
        foreach (var kvp in specialItemRules)
        {
            itemRules.AddRange(kvp.Value.Where(rule => rule.ValueType == ruleType));
        }
    }

    private void AddDefaultRules(string itemName, List<ItemRule> itemRules, RuleType ruleType)
    {
        itemRules.AddRange(GetAttributeRules(itemName));
        itemRules.AddRange(ruleType == RuleType.Quality ? _defaultQualityRules : _defaultSellInRules);
    }

    private List<ItemRule> GetApplicableRules(int sellIn, List<ItemRule> rules, RuleType ruleType)
    {
        var applicableRules = new List<ItemRule>();

        foreach (var rule in rules.Where(o => o.ValueType == ruleType))
        {
            if (rule.ApplicabilityFunction(sellIn))
            {
                applicableRules.Add(rule);
            }
        }

        return applicableRules;
    }

    private int ApplyGrowthFunctions(List<ItemRule> qualityRules, int value)
    {
        foreach (var rule in qualityRules.Where(o => o.CalculationType == CalculationType.Additive))
        {
            value = rule.GrowthFunction(value);
        }

        foreach (var rule in qualityRules.Where(o => o.CalculationType == CalculationType.Multiplicative))
        {
            value = rule.GrowthFunction(value);
        }

        return value;
    }

    private int ApplyQualityConstraints(int maxQuality, int quality)
    {
        if (quality < 0)
            return 0;
        else if (quality > _maxQuality)
            return _maxQuality;
        else
            return quality;
    }
}

public enum CalculationType
{
    Additive = 0,
    Multiplicative
}

public enum GrowthFunctionLevel
{
    Increment = 0,
    TotalValue
}

public enum RuleType
{
    Quality = 0,
    SellIn
}