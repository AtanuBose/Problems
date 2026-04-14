using LinkedListsAndHashMaps;

namespace UnitTests;

public class FloydsCycleFindingTests
{
    /// <summary>
    /// Builds a linked list from values and optionally connects the tail
    /// back to the node at <paramref name="cycleIndex"/> to create a cycle.
    /// </summary>
    private static ListNode? BuildList(int[] values, int cycleIndex = -1)
    {
        if (values.Length == 0) return null;

        ListNode[] nodes = [.. values.Select(v => new ListNode(v))];
        for (int i = 0; i < nodes.Length - 1; i++)
            nodes[i].Next = nodes[i + 1];

        if (cycleIndex >= 0)
            nodes[^1].Next = nodes[cycleIndex]; //^ is the index-from-end operator; a[^x] === a[a.Length - x] 

        return nodes[0];
    }

    #region HasCycle

    [Fact]
    public void HasCycle_NullHead_ReturnsFalse()
    {
        Assert.False(FloydsCycleFinding.HasCycle(null));
    }

    [Fact]
    public void HasCycle_SingleNode_NoCycle_ReturnsFalse()
    {
        var head = new ListNode(1);
        Assert.False(FloydsCycleFinding.HasCycle(head));
    }

    [Fact]
    public void HasCycle_SingleNode_SelfLoop_ReturnsTrue()
    {
        var head = new ListNode(1);
        head.Next = head;
        Assert.True(FloydsCycleFinding.HasCycle(head));
    }

    [Fact]
    public void HasCycle_MultipleNodes_NoCycle_ReturnsFalse()
    {
        var head = BuildList([1, 2, 3, 4, 5]);
        Assert.False(FloydsCycleFinding.HasCycle(head));
    }

    [Fact]
    public void HasCycle_MultipleNodes_CycleAtHead_ReturnsTrue()
    {
        var head = BuildList([1, 2, 3, 4, 5], cycleIndex: 0);
        Assert.True(FloydsCycleFinding.HasCycle(head));
    }

    [Fact]
    public void HasCycle_MultipleNodes_CycleAtMiddle_ReturnsTrue()
    {
        var head = BuildList([1, 2, 3, 4, 5], cycleIndex: 2);
        Assert.True(FloydsCycleFinding.HasCycle(head));
    }

    #endregion

    #region DetectCycleStart

    [Fact]
    public void DetectCycleStart_NullHead_ReturnsNull()
    {
        Assert.Null(FloydsCycleFinding.DetectCycleStart(null));
    }

    [Fact]
    public void DetectCycleStart_NoCycle_ReturnsNull()
    {
        var head = BuildList([1, 2, 3, 4, 5]);
        Assert.Null(FloydsCycleFinding.DetectCycleStart(head));
    }

    [Fact]
    public void DetectCycleStart_SelfLoop_ReturnsSameNode()
    {
        var head = new ListNode(1);
        head.Next = head;
        Assert.Equal(head, FloydsCycleFinding.DetectCycleStart(head));
    }

    [Fact]
    public void DetectCycleStart_CycleAtHead_ReturnsHead()
    {
        ListNode[] nodes = [new(1), new(2), new(3)];
        nodes[0].Next = nodes[1];
        nodes[1].Next = nodes[2];
        nodes[2].Next = nodes[0]; // tail loops back to head

        Assert.Equal(nodes[0], FloydsCycleFinding.DetectCycleStart(nodes[0]));
    }

    [Fact]
    public void DetectCycleStart_CycleAtMiddle_ReturnsCycleEntryNode()
    {
        // 1 -> 2 -> 3 -> 4 -> 5
        //           ↑         |
        //           └─────────┘   cycle entry: node(3) at index 2
        ListNode[] nodes = [new(1), new(2), new(3), new(4), new(5)];
        nodes[0].Next = nodes[1];
        nodes[1].Next = nodes[2];
        nodes[2].Next = nodes[3];
        nodes[3].Next = nodes[4];
        nodes[4].Next = nodes[2];

        Assert.Equal(nodes[2], FloydsCycleFinding.DetectCycleStart(nodes[0]));
    }

    #endregion

    #region CycleLength

    [Fact]
    public void CycleLength_NullHead_ReturnsZero()
    {
        Assert.Equal(0, FloydsCycleFinding.CycleLength(null));
    }

    [Fact]
    public void CycleLength_NoCycle_ReturnsZero()
    {
        var head = BuildList([1, 2, 3, 4, 5]);
        Assert.Equal(0, FloydsCycleFinding.CycleLength(head));
    }

    [Fact]
    public void CycleLength_SelfLoop_ReturnsOne()
    {
        var head = new ListNode(1);
        head.Next = head;
        Assert.Equal(1, FloydsCycleFinding.CycleLength(head));
    }

    [Fact]
    public void CycleLength_CycleOfThree_ReturnsThree()
    {
        // 1 -> 2 -> 3 -> 4 -> 5
        //           ↑         |
        //           └─────────┘   cycle: 3->4->5->3, length = 3
        var head = BuildList([1, 2, 3, 4, 5], cycleIndex: 2);
        Assert.Equal(3, FloydsCycleFinding.CycleLength(head));
    }

    [Fact]
    public void CycleLength_FullCycle_ReturnsNodeCount()
    {
        // 1 -> 2 -> 3 -> 4 -> 5 -> (back to 1), length = 5
        var head = BuildList([1, 2, 3, 4, 5], cycleIndex: 0);
        Assert.Equal(5, FloydsCycleFinding.CycleLength(head));
    }

    #endregion
}
