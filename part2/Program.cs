using part2;

var calc1 = new Calculator(3.0, 2.0, "+");
var calc2 = new Calculator(3.0, 2.0, "-");
var calc3 = new Calculator(3.0, 2.0, "*");
var calc4 = new Calculator(6.0, 2.0, "/");

Console.WriteLine($"result of addition {calc1.Calculate()}");
Console.WriteLine($"result of subtraction {calc2.Calculate()}");
Console.WriteLine($"result of multiplication {calc3.Calculate()}");
Console.WriteLine($"result of division {calc4.Calculate()}");
