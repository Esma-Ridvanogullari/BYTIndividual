using System;

namespace CalculatorApp
{
    public enum Operation
    {
        Add,
        Subtract,
        Multiply,
        Divide
    }
    public class Calculator
    { public double A {get; }
        public double B{get;}
        public Operation OperationType{ get; }
        public Calculator(double a, double b, Operation operation)
        {
            A=a;
            B = b;
            OperationType = operation;
        }
        public double Compute()
        {
            return OperationType switch
            {
                Operation.Add =>A + B,
                Operation.Subtract => A - B,
                Operation.Multiply => A * B,
                Operation.Divide =>B != 0
                    ? A / B
                    : throw new DivideByZeroException("Division by zero is not allowed."),
                _ => throw new NotSupportedException("Unsupported operation.")
            };
        }
    }
}