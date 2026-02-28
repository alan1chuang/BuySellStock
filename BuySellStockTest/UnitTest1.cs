using BuySellStock;

namespace BuySellStockTest
{
    public class Tests
    {
        BuySellStockClass sut;

        [SetUp]
        public void Setup()
        {
            sut = new BuySellStockClass();
        }

        [TestCase(new int[] { 7, 1, 5, 3, 6, 4 }, 5)]
        [TestCase(new int[] { 7, 6, 4, 3, 1 }, 0)]
        public void Test1(int[] prices, int expectedOutput)
        {
            var result = sut.maxProfit(prices);
            Assert.That(result, Is.EqualTo(expectedOutput));
        }

        [TestCase(new int[] { 7, 1, 5, 3, 6, 4 }, 5)]
        [TestCase(new int[] { 7, 6, 4, 3, 1 }, 0)]
        public void Test2(int[] prices, int expectedOutput)
        {
            var result = sut.maxProfit2(prices);
            Assert.That(result, Is.EqualTo(expectedOutput));
        }
    }
}