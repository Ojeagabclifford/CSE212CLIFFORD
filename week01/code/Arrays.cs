public static class Arrays
{
    /// <summary>
    /// This function will produce an array of size 'length' starting with 'number' followed by multiples of 'number'.  For 
    /// example, MultiplesOf(7, 5) will result in: {7, 14, 21, 28, 35}.  Assume that length is a positive
    /// integer greater than 0.
    /// </summary>
    /// <returns>array of doubles that are the multiples of the supplied number</returns>
    /// 
    /// 
    public static double[] MultiplesOf(double number, int length)
    {
                 // THE  SULOTION PLAN TO THE PROGRAM CREATING A LIST THAT HOLDS THE MUTIPLE
        //1. you will first of all need to create an array that hold the the mutiple so you can 
        // display it later[3,6,9] if is number = 3 length = 3
        //2. you will need a varaible name call count this resposeble for mutipling with the number 
        // beacuse it will add 1 as the loop countinue to run for exam at first count will be 1 then 2 then 3
        //
        //you will need a for loop to lopp as long as i which is set as zero is not qeual to the lenght
       // inside the for loop you will write  code that add the mutiple to the arrry through the index number of i

      // creating  a list array to hold the mutiple
        double[] result = new double[length];
        // creating the count varable that will be increase by 1
        var count = 1;

       // creating a for loop that will loop as i is not equal to lenght
        for(int i=0; i <length; i++)
        {


          // seting the number into the array 
            result[i] = (double)number * count;
           // increaseing the count by 1
             count++;


        }
        // TODO Problem 1 Start
        // Remember: Using comments in your program, write down your process for solving this problem
        // step by step before you write the code. The plan should be clear enough that it could
        // be implemented by another person.

        return result; // replace this return statement with your own
    }

    /// <summary>
    /// Rotate the 'data' to the right by the 'amount'.  For example, if the data is 
    /// List<int>{1, 2, 3, 4, 5, 6, 7, 8, 9} and an amount is 3 then the list after the function runs should be 
    /// List<int>{7, 8, 9, 1, 2, 3, 4, 5, 6}.  The value of amount will be in the range of 1 to data.Count, inclusive.
    ///
    /// Because a list is dynamic, this function will modify the existing data list rather than returning a new list.
    /// 
    /// THE  SULOTION PLAN TO THE PROGRAM THAT ROTATE LIST
    /// The first thing i will do is to use getRange to get the last item in the array accourdning to the input the
    /// data count - amount will bring 
    /// So i will then save that array into a varable called array 
    /// i will also remove the data that i have just gotting from get range funtions with a Romove Range method
    /// there after i will then inster the data in the starting of the array that have remain. using Insert Range methods
    /// 
    /// </summary>
    public static void RotateListRight(List<int> data, int amount)
    {
        // Getting the item from index number of data.count - amount
        // saving it in a varable 
        var remender =  data.GetRange(data.Count - amount,amount);

        // remove the item that i had save into remender from the array with the index of data.count - amount


        data.RemoveRange(data.Count - amount, amount);
      ///
      /// inserting the data into the  array starting from index 0
        data.InsertRange(0, remender);

    
        // TODO Problem 2 Start
        // Remember: Using comments in your program, write down your process for solving this problem
        // step by step before you write the code. The plan should be clear enough that it could
        // be implemented by another person.
    }
}
