# LinkedListsAndHashMaps

A collection of algorithmic problems and solutions.

---

## Floyd's Cycle-Finding Algorithm

Also known as the **Tortoise and Hare Algorithm**, Floyd's Cycle-Finding Algorithm is a pointer algorithm that uses two pointers moving through a sequence at different speeds to detect cycles.

### How It Works

1. **Initialization** – Two pointers, `slow` and `fast`, both start at the head of the sequence.
2. **Traversal** – On each step, `slow` advances by **1** node and `fast` advances by **2** nodes.
3. **Cycle Detection** – If a cycle exists, the two pointers will eventually meet inside the cycle. If `fast` or `fast.next` becomes `null`, there is no cycle.
4. **Finding the Cycle Start** *(optional)* – Once a meeting point is found, reset one pointer to the head and advance both one step at a time. The node where they meet again is the **start of the cycle**.

### Visualization

### Complexity

| Property        | Value  |
|-----------------|--------|
| Time Complexity | O(n)   |
| Space Complexity| O(1)   |

### Example – Linked List Cycle Detection (C#)

### Finding the Cycle Entry Point (C#)

### Common Use Cases

- Detecting cycles in **linked lists**
- Finding duplicate numbers in an array (using index as pointer)
- Detecting loops in **graph traversal**
- Functional graphs and **rho (ρ) shaped** sequences

---