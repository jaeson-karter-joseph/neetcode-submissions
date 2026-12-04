/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */

public class Solution {
public ListNode ReverseKGroup(ListNode head, int k)
{
    ListNode dummy = new ListNode(0);
    dummy.next = head;

    ListNode groupPrevious = dummy;

    while (true)
    {
        // 1. Find the kth node
        ListNode kthNode = groupPrevious;

        for (int i = 0; i < k && kthNode != null; i++)
        {
            kthNode = kthNode.next;
        }

        // Fewer than k nodes remain
        if (kthNode == null)
            break;

        // 2. Save the next group's starting node
        ListNode nextGroupHead = kthNode.next;

        // 3. Reverse exactly k nodes
        ListNode previous = nextGroupHead;
        ListNode current = groupPrevious.next;

        while (current != nextGroupHead)
        {
            ListNode next = current.next;

            current.next = previous;

            previous = current;
            current = next;
        }

        // 4. Reconnect the reversed group
        ListNode newGroupTail = groupPrevious.next;

        groupPrevious.next = kthNode;
        groupPrevious = newGroupTail;
    }

    return dummy.next;
}
}
