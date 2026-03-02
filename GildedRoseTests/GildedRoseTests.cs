using GildedRoseKata;
using System.Collections.Generic;
using Xunit;

namespace GildedRoseTests;

public class GildedRoseTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void QualityAndSellInDecreasesEachDay(int daysPassed)
    {
        // Arrange
        int originalSellIn = 10;
        int originalQuality = 10;

        Item item = new Item { Name = "foo", SellIn = originalSellIn, Quality = originalQuality };
        List<Item> items = new List<Item> { item };
        GildedRoseService app = new GildedRoseService(daysPassed, items);

        // Act
        app.Run();

        // Assert
        Assert.Equal(originalSellIn - daysPassed, item.SellIn);
        Assert.Equal(originalQuality - daysPassed, item.Quality);
    }

    [Fact]
    public void QualityDecreasesTwiceAsFastAfterSellByHasPassed()
    {
        // Arrange
        int sellIn = -1;
        int quality = 10;
        int daysPassed = 1;

        Item item = new Item { Name = "foo", SellIn = sellIn, Quality = quality };
        List<Item> items = new List<Item> { item };
        GildedRoseService app = new GildedRoseService(daysPassed, items);

        // Act
        app.Run();

        // Assert
        Assert.Equal(sellIn - daysPassed, item.SellIn);
        Assert.Equal(quality - daysPassed * 2, item.Quality);
    }

    [Fact]
    public void QualityIsNeverNegative()
    {
        // Arrange
        int sellIn = 1;
        int quality = 0;
        int daysPassed = 1;

        Item item = new Item { Name = "foo", SellIn = sellIn, Quality = quality };
        List<Item> items = new List<Item> { item };
        GildedRoseService app = new GildedRoseService(daysPassed, items);

        // Act
        app.Run();

        // Assert
        Assert.Equal(sellIn - daysPassed, item.SellIn);
        Assert.Equal(quality, item.Quality);
    }

    [Fact]
    public void AgedBrieIncreasesWithQuality()
    {
        // Arrange
        int sellIn = -1;
        int quality = 10;
        int daysPassed = 1;

        Item item = new Item { Name = "Aged Brie", SellIn = sellIn, Quality = quality };
        List<Item> items = new List<Item> { item };
        GildedRoseService app = new GildedRoseService(daysPassed, items);

        // Act
        app.Run();

        // Assert
        Assert.Equal(sellIn - daysPassed, item.SellIn);
        Assert.Equal(quality + 1, item.Quality);
    }

    [Fact]
    public void ItemWithAgedBrieInNameIncreasesWithQuality()
    {
        // Arrange
        int sellIn = -1;
        int quality = 10;
        int daysPassed = 1;

        Item item = new Item { Name = "Very Aged Brie", SellIn = sellIn, Quality = quality };
        List<Item> items = new List<Item> { item };
        GildedRoseService app = new GildedRoseService(daysPassed, items);

        // Act
        app.Run();

        // Assert
        Assert.Equal(sellIn - daysPassed, item.SellIn);
        Assert.Equal(quality + 1, item.Quality);
    }

    [Fact]
    public void MultipleItemsAreHandled()
    {
        // Arrange
        int sellIn = -1;
        int quality = 10;
        int daysPassed = 1;

        Item item = new Item { Name = "Very Aged Brie", SellIn = sellIn, Quality = quality };
        Item item2 = new Item { Name = "foo", SellIn = sellIn, Quality = quality };

        List<Item> items = new List<Item> { item, item2 };
        GildedRoseService app = new GildedRoseService(daysPassed, items);

        // Act
        app.Run();

        // Assert
        Assert.Equal(sellIn - daysPassed, item.SellIn);
        Assert.Equal(quality + 1, item.Quality);
        Assert.Equal(sellIn - daysPassed, item2.SellIn);
        Assert.Equal(quality - 2, item2.Quality);
    }

    [Fact]
    public void QualityNeverExceeds40()
    {
        // Arrange
        int sellIn = 1;
        int quality = 40;
        int daysPassed = 1;

        Item item = new Item { Name = "Aged Brie", SellIn = sellIn, Quality = quality };
        List<Item> items = new List<Item> { item };
        GildedRoseService app = new GildedRoseService(daysPassed, items);

        // Act
        app.Run();

        // Assert
        Assert.Equal(sellIn - daysPassed, item.SellIn);
        Assert.Equal(quality, item.Quality);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(-1)]
    public void SulfurasDoesNotDegradeInQualityOrSellIn(int sellIn)
    {
        // Arrange
        int quality = 40;
        int daysPassed = 5;

        Item item = new Item { Name = "Sulfuras, Hand of Ragnaros", SellIn = sellIn, Quality = quality };
        List<Item> items = new List<Item> { item };
        GildedRoseService app = new GildedRoseService(daysPassed, items);

        // Act
        app.Run();

        // Assert
        Assert.Equal(sellIn, item.SellIn);
        Assert.Equal(quality, item.Quality);
    }

    [Fact]
    public void BackStagePassesQualityIncreasesBy1Before7DaysWithinSellIn()
    {
        // Arrange
        int sellIn = 8;
        int quality = 10;
        int daysPassed = 1;

        Item item = new Item { Name = "Backstage passes", SellIn = sellIn, Quality = quality };
        List<Item> items = new List<Item> { item };
        GildedRoseService app = new GildedRoseService(daysPassed, items);

        // Act
        app.Run();

        // Assert
        Assert.Equal(sellIn - daysPassed, item.SellIn);
        Assert.Equal(quality + daysPassed, item.Quality);
    }

    [Theory]
    [InlineData(7)]
    [InlineData(6)]
    [InlineData(5)]
    [InlineData(4)]
    [InlineData(3)]
    public void BackStagePassesQualityIncreasesBy3Between7And3DaysWithinSellIn(int sellIn)
    {
        // Arrange
        int quality = 10;
        int daysPassed = 1;

        Item item = new Item { Name = "Backstage passes", SellIn = sellIn, Quality = quality };
        List<Item> items = new List<Item> { item };
        GildedRoseService app = new GildedRoseService(daysPassed, items);

        // Act
        app.Run();

        // Assert
        Assert.Equal(sellIn - daysPassed, item.SellIn);
        Assert.Equal(quality + daysPassed * 3, item.Quality);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void BackStagePassesQualityIncreasesBy4Between2And1DaysWithinSellIn(int sellIn)
    {
        // Arrange
        int quality = 10;
        int daysPassed = 1;

        Item item = new Item { Name = "Backstage passes", SellIn = sellIn, Quality = quality };
        List<Item> items = new List<Item> { item };
        GildedRoseService app = new GildedRoseService(daysPassed, items);

        // Act
        app.Run();

        // Assert
        Assert.Equal(sellIn - daysPassed, item.SellIn);
        Assert.Equal(quality + daysPassed * 4, item.Quality);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void BackStagePassesQualityDropsToZeroAfterSellIn(int sellIn)
    {
        // Arrange
        int quality = 10;
        int daysPassed = 1;

        Item item = new Item { Name = "Backstage passes", SellIn = sellIn, Quality = quality };
        List<Item> items = new List<Item> { item };
        GildedRoseService app = new GildedRoseService(daysPassed, items);

        // Act
        app.Run();

        // Assert
        Assert.Equal(sellIn - daysPassed, item.SellIn);
        Assert.Equal(0, item.Quality);
    }

    [Fact]
    public void ConjuredItemsDegradeTwiceAsFastAsNormalItems()
    {
        // Arrange
        int sellIn = 10;
        int quality = 40;
        int daysPassed = 1;

        Item item = new Item { Name = "Conjured", SellIn = sellIn, Quality = quality };
        List<Item> items = new List<Item> { item };
        GildedRoseService app = new GildedRoseService(daysPassed, items);

        // Act
        app.Run();

        // Assert
        Assert.Equal(sellIn - daysPassed, item.SellIn);
        Assert.Equal(quality - daysPassed * 2, item.Quality);
    }

    [Fact]
    public void ConjuredItemsDontResultInNegativeQuality()
    {
        // Arrange
        int sellIn = 1;
        int quality = 0;
        int daysPassed = 1;

        Item item = new Item { Name = "Conjured", SellIn = sellIn, Quality = quality };
        List<Item> items = new List<Item> { item };
        GildedRoseService app = new GildedRoseService(daysPassed, items);

        // Act
        app.Run();

        // Assert
        Assert.Equal(sellIn - daysPassed, item.SellIn);
        Assert.Equal(quality, item.Quality);
    }

    [Theory]
    [InlineData("Aged Brie", 9, 21)]
    [InlineData("Backstage passes", 9, 21)]
    [InlineData("Sulfuras, Hand of Ragnaros", 10, 20)]
    public void ConjuredAttributeCannotBeAppliedToSpecialItems(string itemName, int expectedSellIn, int expectedQuality)
    {
        // Arrange
        int sellIn = 10;
        int quality = 20;
        int daysPassed = 1;

        Item item = new Item { Name = "Conjured" + itemName, SellIn = sellIn, Quality = quality };
        List<Item> items = new List<Item> { item };
        GildedRoseService app = new GildedRoseService(daysPassed, items);

        // Act
        app.Run();

        // Assert
        Assert.Equal(expectedSellIn, item.SellIn);
        Assert.Equal(expectedQuality, item.Quality);
    }
}