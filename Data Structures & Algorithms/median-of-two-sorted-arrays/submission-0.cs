
public class Solution
{
    public double FindMedianSortedArrays(int[] nums1, int[] nums2)
    {
        // Always perform binary search on the smaller array.
        // This minimizes the search space and prevents invalid partitions.
        if (nums1.Length > nums2.Length)
        {
            return FindMedianSortedArrays(nums2, nums1);
        }

        int m = nums1.Length;
        int n = nums2.Length;

        // Binary search boundaries on the smaller array.
        int left = 0;
        int right = m;

        // Number of elements that must be on the left partition.
        int half = (m + n + 1) / 2;

        while (left <= right)
        {
            // Partition position in nums1.
            int mid1 = left + (right - left) / 2;

            // Remaining elements needed from nums2.
            int mid2 = half - mid1;

            // Boundary values of both partitions.
            // Use int.MinValue / int.MaxValue for empty sides.
            int left1 = mid1 == 0
                ? int.MinValue
                : nums1[mid1 - 1];

            int right1 = mid1 == m
                ? int.MaxValue
                : nums1[mid1];

            int left2 = mid2 == 0
                ? int.MinValue
                : nums2[mid2 - 1];

            int right2 = mid2 == n
                ? int.MaxValue
                : nums2[mid2];

            // Check whether we found a valid partition.
            if (left1 <= right2 && left2 <= right1)
            {
                // Odd number of elements:
                // Median is the largest element on the left.
                if ((m + n) % 2 == 1)
                {
                    return Math.Max(left1, left2);
                }

                // Even number of elements:
                // Median is the average of the two middle elements.
                int maxLeft = Math.Max(left1, left2);
                int minRight = Math.Min(right1, right2);

                return ((double)maxLeft + minRight) / 2;
            }
            else if (left1 > right2)
            {
                // Too many elements taken from nums1.
                // Move partition in nums1 to the left.
                right = mid1 - 1;
            }
            else
            {
                // Too few elements taken from nums1.
                // Move partition in nums1 to the right.
                left = mid1 + 1;
            }
        }

        // Given the problem constraints, a valid partition always exists.
        throw new InvalidOperationException("Invalid input arrays.");
    }
}
