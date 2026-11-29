public class Solution {
    public int MaxProfit(int[] prices) {
        int minPrice = int.MaxValue;
        int maxProfit = 0;
        foreach(int price in prices){
            int profit = price - minPrice;
            maxProfit = Math.Max(profit, maxProfit);
            minPrice = Math.Min(price, minPrice);
        }
        return maxProfit;
        
    }
}
