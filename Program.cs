using ClassDemo;



// Book book=new Book("Агар ҷавонӣ медонист…","Башир Усмон",2019);

// book.GetInfo();
// Console.WriteLine(book.IsPublishedRecently());
Circle circle = new Circle();
double radius = Convert.ToDouble(Console.ReadLine());
circle.SetRadius(radius);
double getArea=circle.GetArea();
System.Console.WriteLine(getArea);
double getDiameter=circle.GetDiameter();
System.Console.WriteLine(getDiameter);
double getCircumference=circle.GetCircumference();
System.Console.WriteLine(getCircumference);