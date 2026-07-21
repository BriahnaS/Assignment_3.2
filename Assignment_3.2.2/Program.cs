//Declared variables
int size = 0;
// Getting the size of the matrices
Console.Write("Please enter the size of your matrix (less than 5): ");
size = Convert.ToInt32(Console.ReadLine());

int[,] matrix1 = new int[size, size];
int[,] matrix2 = new int[size, size];


// Calling method and running program
CreateMatrix(matrix1);
CreateMatrix(matrix2);
Console.WriteLine("The First matrix is: ");
DisplayMatrix(matrix1);
Console.WriteLine("The Second matrix is: ");
DisplayMatrix(matrix2);
Console.WriteLine("The Addition of two matrices is: ");
int[,] sum = AddMatrices(matrix1, matrix2);
DisplayMatrix(sum);



void CreateMatrix(int[,] matrix)
{
    // Create matrix and input data
    
    for (int i = 0; i < size; i++)
    {
        for (int j = 0; j < size; j++)
        {
            Console.Write($"Please enter element [{i},{j}] for: ");
            int number = Convert.ToInt32(Console.ReadLine());
            matrix[i,j] = number;
            Console.WriteLine();
        }
    }
}

int[,] AddMatrices(int[,] matrix1, int[,] matrix2)
{
    int[,] result = new int[size, size];

    for (int i = 0; i < size; i++)
    {
        for (int j = 0; j < size; j++)
        {
            result[i, j] = matrix1[i, j] + matrix2[i, j];
        }
    }
    return result;
}

void DisplayMatrix(int[,] matrix)
{
    for (int i = 0; i < size; i++)
    {
        for (int j = 0; j < size; j++) 
        {
            Console.Write(matrix[i, j] + " ");
        }
        Console.WriteLine();
    }
    Console.WriteLine();

}