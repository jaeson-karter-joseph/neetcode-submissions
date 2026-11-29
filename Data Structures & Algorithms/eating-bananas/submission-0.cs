public class Solution {
    public int MinEatingSpeed(int[] piles, int h) {
        int left = 0;
        int right = piles.Max();

        while(left <= right){
            int mid = left + (right - left)/2;
            long totalHours = 0;

            foreach(int pile in piles){
                int hours = (int)Math.Ceiling((double)pile/mid);
                totalHours+=hours;
            }

            if(totalHours<=h){
                right = mid- 1;                
            }else{
                left = mid+1;
            }
        }
        return left;
        
    }
}
