using Assignment_3._2._3.Models;

Circle circle1 = new Circle(12.45);
Circle circle2 = new Circle(42.49);

double areaSum = circle1 + circle2;
Console.WriteLine($"The sum of the two areas is {areaSum}.");
Console.WriteLine();
double areaDiff = circle1 - circle2;
Console.WriteLine($"The difference of the two areas is {areaDiff.ToString("F2")}.");


