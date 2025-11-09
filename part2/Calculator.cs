namespace part2;

public class Calculator
{
   private double _a;
   private double _b;
   private string _operation;

   public Calculator(double a, double b, string operation)
   {
      _a = a;
      _b = b;
      _operation = operation;
   }

   public double Calculate()
   {
      return _operation switch
      {
         "+" => _a + _b,
         "-" => _a - _b,
         "*" => _a * _b,
         "/" => _b != 0 ? _a / _b : throw new DivideByZeroException("division by zero"),
         _ => throw new FormatException($"Unknown operation: {_operation}")
      };
   }
}