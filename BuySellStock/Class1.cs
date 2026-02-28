using System.Diagnostics;
using System.Numerics;

namespace BuySellStock
{
    public class BuySellStockClass
    {
        public int maxProfit(int[] prices)
        {
            var maxProfit = 0;
            for (int i = 0; i<prices.Length-1; i++)
            {
                for(int j = i+1; j<prices.Length; j++)
                {
                    if (prices[j] > prices[i] && (prices[j] - prices[i]) > maxProfit)
                    {
                        maxProfit = prices[j] - prices[i];
                    }
                }
            }
            
            return maxProfit;
        }

        public int maxProfit2(int[] prices)
        {
            var maxProfit = 0;
            var sellPoint = 0;
            var buyPoint = 0;
            var pricesList = prices.ToList();

            while(sellPoint <= buyPoint)
            {
                int buyPrice = pricesList.Min();
                buyPoint = pricesList.IndexOf(buyPrice);

                int sellPrice = pricesList.Max();
                sellPoint = pricesList.IndexOf(sellPrice);


                if (sellPoint > buyPoint)
                {
                    maxProfit = sellPrice - buyPrice;
                    return maxProfit;
                }
                else if(pricesList.Count == 1)
                {
                    return 0;
                }
                else
                {
                    pricesList.Remove(sellPrice);
                }
            }
            return maxProfit;
        }
    }
}
