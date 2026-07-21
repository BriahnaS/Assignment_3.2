using System.Numerics;

// Initializing a new array
int[] numbers = new int[4];

// Call method to create array
CreateArray(numbers);
string joined = string.Join(", ", numbers); // used the area to create a joined string to display

// Call methods for calculating the sum and mean
int sum = Sum(numbers);
double mean = Mean(numbers);

// Display the sum and mean
Console.WriteLine($"The average of {joined} is : {mean.ToString("F2")}");
Console.WriteLine($"The total is: {sum}");

// Method to create array
void CreateArray(int[] array)
{
    for (int i = 0; i < 4; i++)
    {
        Console.WriteLine($"Please enter the {AddOrdinal(i + 1)} number: ");
        array[i] = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine();
    }

}

// Method to sum the numbers in an array
static int Sum(params int[] numbers)
{
    int sum = 0;
    foreach (int num in numbers)
    {
        sum += num;
    }
    return sum;
}

// Method to caluclate the mean of the numbers in the array
static double Mean(params int[] numbers)
{
    double sum = Sum(numbers);
    return sum / numbers.Length;
}

// Method for displaying ordinal numbers
static string AddOrdinal(int number)
{
    // Handle special cases for 11th, 12th, and 13th
    if (number % 100 >= 11 && number % 100 <= 13)
        return number + "th";
    // Handle general cases
    return number + (number % 10) switch
    {
        1 => "st",
        2 => "nd",
        3 => "rd",
        _ => "th"
    };
}