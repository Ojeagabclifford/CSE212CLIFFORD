using Microsoft.VisualStudio.TestTools.UnitTesting;

// TODO Problem 2 - Write and run test cases and fix the code to match requirements.

[TestClass]
public class PriorityQueueTests
{
    [TestMethod]
    // Scenario: This will check if the the function Enqueu is really adding item into the last index of the list
    // Expected Result: ("[Apple (Pri:1), Banana (Pri:2), Rice (Pri:3)]
    // Defect(s) Found: 
    public void TestPriorityQueue_1()
    {
         var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("Apple", 1);
    priorityQueue.Enqueue("Banana", 2);
     priorityQueue.Enqueue("Rice", 3);

    // Assert — check the expected result
    Assert.AreEqual("[Apple (Pri:1), Banana (Pri:2), Rice (Pri:3)]", priorityQueue.ToString());


         

       
    }

    [TestMethod]
    // Scenario: This to chcek if the item dequeue is the item with the hihgets priority
    // Expected Result: The value of Rice which is  highest priority in the list
    // Defect(s) Found: 

    public void TestPriorityQueue_2()
    {


         var priorityQueue = new PriorityQueue();
      priorityQueue.Enqueue("Apple", 1);
    priorityQueue.Enqueue("Banana", 2);
     priorityQueue.Enqueue("Rice", 3);

    // Assert — check the expected result
    Assert.AreEqual("Rice", priorityQueue.Dequeue());
         
       
    }
     [TestMethod]
     

    // Scenario: This to chcek if the item is empty it will try and erro message

    // Expected Result:this will returned an erro message "The queue is empty."
    // Defect(s) Found: 
    public void TestPriorityQueue_4()
    {
         var priorityQueue = new PriorityQueue();

        try
        {
           priorityQueue.Dequeue();
            Assert.Fail("The queue is empty.");
        }
        catch (InvalidOperationException e)
        {
            Assert.AreEqual("The queue is empty.", e.Message);
        }
        catch (AssertFailedException)
        {
            throw;
        }
        catch (Exception e)
        {
            Assert.Fail(
                 string.Format("Unexpected exception of type {0} caught: {1}",
                                e.GetType(), e.Message)
            );
        }
    }


    // Add more test cases as needed below.
}

    // Scenario: This to chcek if the item is empty it will try and erro message

    // Expected Result: The value of Rice which is  highest priority in the list
    // Defect(s) Found: 

