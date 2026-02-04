using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_4._1._2
{
    enum CalcOp { Add, Subtract, Multiply, Divide }

    internal class Math:ICalculator
    {
        private double result = 0;

        public double Result { get { return result; } set { this.result = value; } }
        public double Add(double a, double b)
        {
            return a + b; 
        }
        public double Subtract(double a, double b)
        {
            return a - b; 
        }
        public double Multiply(double a, double b)
        {
            return a * b; 
        }
        public double Divide(double a, double b)
        {
            return a / b; 
        }
        public double Evaluate()
        {
            return result;
        }
        public double Percentage(double a)
        {
            return a / 100;
        }
    }
}
