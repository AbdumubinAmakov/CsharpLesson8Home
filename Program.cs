using ClassDemo;



// Book book=new Book("Агар ҷавонӣ медонист…","Башир Усмон",2019);

// book.GetInfo();
// Console.WriteLine(book.IsPublishedRecently());

// Task2
// Circle circle = new Circle();
// double radius = Convert.ToDouble(Console.ReadLine());
// circle.SetRadius(radius);
// double getArea=circle.GetArea();
// System.Console.WriteLine(getArea);
// double getDiameter=circle.GetDiameter();
// System.Console.WriteLine(getDiameter);
// double getCircumference=circle.GetCircumference();
// System.Console.WriteLine(getCircumference);

//Task3
Data data = new Data();
Console.Write("Day: ");
int day = Convert.ToInt32(Console.ReadLine());
Console.Write("Month: ");
int month = Convert.ToInt32(Console.ReadLine());
Console.Write("Year: ");
int year = Convert.ToInt32(Console.ReadLine());
data.SetData(day, month, year);


string toString = data.ToString();
System.Console.WriteLine(toString);