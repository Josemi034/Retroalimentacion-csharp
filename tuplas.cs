var pt = (X: 1, Y: 2);
var slope = (double)pt.Y / (double)pt.X;
Console.WriteLine($"A line from the orirgin to the point {pt} has a slope of {slope}. ");



pt.X = pt.X + 5;
Console.WriteLine($"The point is now at {pt}.");

var pt2 = pt with { Y = 10};
Console.WriteLine($"The point 'pt' is at {pt2}");

var subscript = (A: 0, B:0 );
subscript = pt;
Console.WriteLine(subscript);


var namedData = (Name: "Morning observation", Tem: 17, Wind: 4);
var person = (FirstName: "", LastName: "");
var order = (Product: "Guitar picks", style: "triangle", quantity: 500, UniPrice: 0.10m);
Console.ReadKey();