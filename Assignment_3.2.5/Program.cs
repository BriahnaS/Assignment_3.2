int[] array = new int[3];

Console.WriteLine(Search([1, 5, 3], 5));
Console.WriteLine();
Console.WriteLine(Search([9, 8, 3], 3));
Console.WriteLine();
Console.WriteLine(Search([1, 2, 3], 4));

static int Search(int[] array, int lostNumber)
{
    for (int i = 0; i < array.Length; i++)
    {
        if (array[i] == lostNumber)
        {
            return i;
        }
    }
    return -1;
}