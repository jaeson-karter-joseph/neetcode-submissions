public class Solution
{
    public int CoinChange(int[] coins, int amount)
    {
        // dp[i] = minimum coins needed to make amount i.
        int[] dp = new int[amount + 1];

        // Initially assume every amount is impossible.
        Array.Fill(dp, amount + 1);

        // Zero amount requires zero coins.
        dp[0] = 0;

        // Calculate the minimum coins for each amount.
        for (int currentAmount = 1;
             currentAmount <= amount;
             currentAmount++)
        {
            foreach (int coin in coins)
            {
                if (coin <= currentAmount)
                {
                    dp[currentAmount] = Math.Min(
                        dp[currentAmount],
                        1 + dp[currentAmount - coin]
                    );
                }
            }
        }

        // If we couldn't find a valid combination,
        // return -1.
        return dp[amount] > amount ? -1 : dp[amount];
    }
}

/*
Time Complexity: O(amount * coins.Length)
Space Complexity: O(amount)

We calculate each amount once and try every coin.
*/