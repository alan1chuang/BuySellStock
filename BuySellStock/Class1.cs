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
    }
}
