namespace LinkedListsAndHashMaps;

public class ListNode(int val)
{
    public int Val { get; set; } = val;
    public ListNode? Next { get; set; }
}

public class FloydsCycleFinding
{
    /// <summary>
    /// Detects whether a cycle exists in a linked list.
    /// Time Complexity: O(n) | Space Complexity: O(1)
    /// </summary>
    public static bool HasCycle(ListNode? head)
    {
        ListNode? slow = head;
        ListNode? fast = head;

        while (fast is not null && fast.Next is not null)
        {
            slow = slow!.Next;
            fast = fast.Next.Next;

            if (slow == fast)
                return true; // Tortoise and hare met — cycle detected
        }

        return false;
    }

    /// <summary>
    /// Returns the node where the cycle begins, or null if no cycle exists.
    /// Time Complexity: O(n) | Space Complexity: O(1)
    /// </summary>
    public static ListNode? DetectCycleStart(ListNode? head)
    {
        ListNode? slow = head;
        ListNode? fast = head;

        while (fast is not null && fast.Next is not null)
        {
            slow = slow!.Next;
            fast = fast.Next.Next;

            if (slow == fast)
            {
                // Reset slow to head; advance both pointers one step at a time
                slow = head;
                while (slow != fast)
                {
                    slow = slow!.Next;
                    fast = fast!.Next;
                }
                return slow; // Entry point of the cycle
            }
        }

        return null; // No cycle found
    }

    /// <summary>
    /// Returns the length of the cycle, or 0 if no cycle exists.
    /// Time Complexity: O(n) | Space Complexity: O(1)
    /// </summary>
    public static int CycleLength(ListNode? head)
    {
        ListNode? slow = head;
        ListNode? fast = head;

        while (fast is not null && fast.Next is not null)
        {
            slow = slow!.Next;
            fast = fast.Next.Next;

            if (slow == fast)
            {
                // Count nodes in the cycle from the meeting point
                int length = 1;
                ListNode? current = slow!.Next;
                while (current != slow)
                {
                    current = current!.Next;
                    length++;
                }
                return length;
            }
        }

        return 0;
    }
}
