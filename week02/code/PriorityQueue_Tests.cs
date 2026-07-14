using Microsoft.VisualStudio.TestTools.UnitTesting;

// TODO Problem 2 - Write and run test cases and fix the code to match requirements.

[TestClass]
public class PriorityQueueTests
{
    [TestMethod]
    // Scenario: Enqueue multiple items with different priorities and dequeue.
    // Expected Result: The item with the highest priority should be returned.
    // Defect(s) Found: The original loop condition "index < _queue.Count - 1" 
    // misses the last item in the list, and the logic fails to remove the item from the list.
    public void TestPriorityQueue_HighestPriorityReturned()
    {
        var pq = new PriorityQueue();
        pq.Enqueue("Low", 1);
        pq.Enqueue("High", 10);
        pq.Enqueue("Medium", 5);

        Assert.AreEqual("High", pq.Dequeue());
    }

    [TestMethod]
    // Scenario: Enqueue multiple items with the same high priority.
    // Expected Result: The item added first (FIFO) should be returned first.
    // Defect(s) Found: The original code used ">=" instead of ">" when comparing 
    // priorities, causing it to prefer the last item added instead of the first.
    public void TestPriorityQueue_EqualPriorityFIFO()
    {
        var pq = new PriorityQueue();
        pq.Enqueue("First", 5);
        pq.Enqueue("Second", 5);

        Assert.AreEqual("First", pq.Dequeue());
    }

    [TestMethod]
    // Scenario: Dequeue from an empty queue.
    // Expected Result: InvalidOperationException with message "The queue is empty."
    // Defect(s) Found: None (This was implemented correctly in the original).
    public void TestPriorityQueue_EmptyThrows()
    {
        var pq = new PriorityQueue();
        try
        {
            pq.Dequeue();
            Assert.Fail("Exception should have been thrown.");
        }
        catch (InvalidOperationException e)
        {
            Assert.AreEqual("The queue is empty.", e.Message);
        }
    }
}