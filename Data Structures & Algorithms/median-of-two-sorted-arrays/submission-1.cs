public class Solution {
    public double FindMedianSortedArrays(int[] nums1, int[] nums2) {
        int l1 = nums1.Length;
        int l2 = nums2.Length;
        int[] merge = new int[l1 + l2];
        int i = 0;
        int j = 0;
        int k = 0;
        double ans = 0;
        while (i < l1 && j < l2) {
            if (nums1[i] < nums2[j]) {
                merge[k] = nums1[i];
                i++;
            } else {
                merge[k] = nums2[j];
                j++;
            }
            k++;
        }

        while (i < l1) {
            merge[k] = nums1[i];
            i++;
            k++;
        }

        while (j < l2) {
            merge[k] = nums2[j];
            j++;
            k++;
        }

        k = l1 + l2;
        if (k % 2 == 0) {
            ans = (double)(merge[k / 2] + merge[(k / 2) - 1]) / 2.0;
        } else {
            ans = (double)(merge[k / 2]) / 1.0;
        }
        return ans;
    }
}
