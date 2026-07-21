using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_3._2._3.Models
{
    internal class Circle
    {
        public double Area { get; set; }

        // Constructor-- not needed??
        public Circle(double area)
        {
            Area = area;
        }

        public static double operator +(Circle a, Circle b)
        {
            return a.Area + b.Area;
        }

        public static double operator -(Circle a, Circle b)
        {
            return a.Area - b.Area;
        }

    }
}
