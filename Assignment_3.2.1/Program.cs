int[,] numbers = { { 2, 433, 4 }, { 1, 24, 126 } };
FormatArray(numbers);

void FormatArray(int[,] numbers)
{
    int maxWidth = 0;
    foreach (int num in numbers)
    {
        int len = num.ToString().Length;
        if (len > maxWidth) 
            maxWidth = len;
    }

    for (int i = 0; i < numbers.GetLength(0); i++)
    {
        for (int j = 0; j < numbers.GetLength(1); j++)
        {
            Console.Write(" | " + numbers[i, j].ToString().PadLeft(maxWidth));
        }
        Console.Write(" | ");
        Console.WriteLine();
    }
}
