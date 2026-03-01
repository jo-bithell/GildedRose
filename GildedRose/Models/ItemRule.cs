using GildedRoseKata.Enums;
using System;

namespace GildedRoseKata.Models
{
    public class ItemRule
    {
        public ItemRule(Func<int, bool> applicabilityFunction,
            Func<int, int> growthFunction,
            CalculationType calculationType = CalculationType.Additive,
            GrowthFunctionLevel growthFunctionLevel = GrowthFunctionLevel.Increment,
            RuleType valueType = RuleType.Quality)
        {
            ApplicabilityFunction = applicabilityFunction;
            GrowthFunction = growthFunction;
            CalculationType = calculationType;
            GrowthFunctionLevel = growthFunctionLevel;
            ValueType = valueType;
        }

        public Func<int, bool> ApplicabilityFunction;
        public Func<int, int> GrowthFunction;
        public CalculationType CalculationType;
        public GrowthFunctionLevel GrowthFunctionLevel;
        public RuleType ValueType;
    }
}
