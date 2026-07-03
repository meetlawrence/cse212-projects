public static class Arrays
{
    /// <summary>
    /// This function will produce an array of size 'length' starting with 'number' followed by multiples of 'number'.  For 
    /// example, MultiplesOf(7, 5) will result in: {7, 14, 21, 28, 35}.  Assume that length is a positive
    /// integer greater than 0.
    /// </summary>
    /// <returns>array of doubles that are the multiples of the supplied number</returns>
    public static double[] MultiplesOf(double number, int length)
    {
        // 1. Create a double array named 'multiples' with the specified 'length'.
        // 2. Start a loop that runs 'length' times (from i = 0 to length - 1).
        // 3. For each iteration, calculate the value by multiplying 'number' 
        //    by (i + 1) to get the 1st, 2nd, 3rd, etc., multiple.
        // 4. Store this value in the array at the current index.
        // 5. Return the finished array.

        double[] multiples = new double[length];

        for (int i = 0; i < length; i++)
        {
            multiples[i] = number * (i + 1);
        }

        return multiples;
    }
    /// <summary>
    /// Rotate the 'data' to the right by the 'amount'.  For example, if the data is 
    /// List<int>{1, 2, 3, 4, 5, 6, 7, 8, 9} and an amount is 3 then the list after the function runs should be 
    /// List<int>{7, 8, 9, 1, 2, 3, 4, 5, 6}.  The value of amount will be in the range of 1 to data.Count, inclusive.
    ///
    /// Because a list is dynamic, this function will modify the existing data list rather than returning a new list.
    /// </summary>
    public static void RotateListRight(List<int> data, int amount)
    {
        // 1. If the list is empty or the amount is 0, no rotation is needed; return immediately.
        // 2. Adjust the 'amount' to ensure it handles cases where amount > data.Count 
        //    using modulus (amount = amount % data.Count).
        // 3. Identify the split point: The elements that will move to the front start at 
        //    index (data.Count - amount).
        // 4. Extract the last 'amount' elements into a temporary sub-list.
        // 5. Remove those same elements from the end of the original list.
        // 6. Insert the temporary sub-list elements at the beginning of the original list 
        //    using InsertRange at index 0.

        if (data == null || data.Count == 0 || amount <= 0) return;

        // Simplify amount if it is greater than list size
        amount %= data.Count;
        if (amount == 0) return;

        // Calculate the starting index of the part to move to the front
        int splitIndex = data.Count - amount;

        // Get the range of items that need to move to the front
        List<int> itemsToMove = data.GetRange(splitIndex, amount);

        // Remove these items from their original position
        data.RemoveRange(splitIndex, amount);

        // Insert these items at the beginning of the list
        data.InsertRange(0, itemsToMove);
    }
}
