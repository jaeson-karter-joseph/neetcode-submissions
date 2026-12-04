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
    public ListNode MergeKLists(ListNode[] lists) {
        PriorityQueue<ListNode, int> minHeap = new();

        foreach(ListNode node in lists){
            if(node !=null){
                minHeap.Enqueue(node, node.val);
            }
        }

        ListNode dummy =  new ListNode(0);
        ListNode tail = dummy;

        while(minHeap.Count > 0){
            ListNode smallest = minHeap.Dequeue();

            tail.next = smallest;
            tail = tail.next;

            if(smallest.next != null){
                minHeap.Enqueue(smallest.next, smallest.next.val);
            }
        }

        tail.next= null;

        return dummy.next;
        
    }
}
