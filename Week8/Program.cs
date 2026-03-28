
using Week8;

// Value type demo
Point p1 = new Point { X = 1, Y = 2 };
Point p2 = p1;
p2.X = 5;
p2.Y = 10;
p1.Print();
p2.Print();
Console.WriteLine();
// Reference type demo
PointRef r1 = new PointRef { X = 1, Y = 2 };
PointRef r2 = r1;
r2.X = 5;
r2.Y = 10;
r1.Print();
r2.Print();
Console.WriteLine();
// Boxing demo
BoxingTester.Test();