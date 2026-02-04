using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_4._1._2
{
    internal interface ICalculator
    {
        double Add(double a, double b);
        double Subtract(double a, double b);
        double Multiply(double a, double b);
        double Divide(double a, double b);
        double Evaluate();
        double Percentage(double a);
    }
}
