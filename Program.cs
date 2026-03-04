using oop2;

#region Part1
#region Q1
/*
Consider the following class:
a) Identify at least two problems with this design from an encapsulation perspective.
public field Owner and Balance.
no setter or getter to control access to these fields to prevent invalid data.

b) Describe how you would fix this class to follow proper encapsulation principles. You do not need to write the full code.
using properties instead of public fields and set proper validation in the setter;

c) Explain why exposing fields directly (as public) is considered a bad practice in OOP.
Because it leads to exposing the state of the object without control or validation,
which can lead to bugs and security issues.
*/
#endregion

#region Q2
/*
What is the difference between a field and a property in C#?
Can a property contain logic?
Give an example of a read-only property that returns a calculated value.

- A property provide controlling access, validation and encapsulation due to its getter and setter,
while a field is just a variable that holds data.
- Yes, a property can contain logic in its getter and setter.
*/

// Rectangle rectangle = new Rectangle(5, 5);
// Console.WriteLine(rectangle.Area); // Output: 25

// public class Rectangle
// {
//     private double _width;
//     private double _height;

//     public Rectangle(double width, double height)
//     {
//         _width = width;
//         _height = height;
//     }

//     public double Area => _width * _height;
// }

#endregion

#region Q3
/*
a) What is `this[int index]` called? Explain its purpose.
It's indexer, it allows objects to be treated like collecions (using index to access elements).

b) What happens if someone writes `register[10] = "Ali";` ? How would you make the indexer safer?
App will crash with an IndexOutOfRangeException. 
To make it safer,
we can add validation in the setter to check if the index is within the bounds of the array.

c) Can a class have more than one indexer? If yes, give an example of when that would be useful.
Yes, by overloading the indexer with different parameter,
it's useful when there are multiple ways to access the data,
like accessing an element by index or searching the name in the array.
*/
#endregion

#region Q4
/*
a) What does the `static` keyword mean on `TotalOrders`? How is it different from the `Item` field?
It means that 'TotalOrders' belongs to the class itself not to the objects,
while 'Item' is a normal field that belongs to each object of the class.

b) Can a static method inside `Order` access the `Item` field directly? Why or why not?
No, static methods can't access instance fields because they don't belong to specific objects.
*/
#endregion
#endregion

#region Part2
#region a
Cinema cinema = new();

Console.WriteLine("============ Tikcet Booking ============");

for (int i = 0; i < 3; i++)
{
    Console.WriteLine($"\nEnter Data for Ticket {i + 1}:");
    Console.Write("Movie name: ");
    string movieName = Console.ReadLine() ?? string.Empty;

    Console.Write("Ticket type (0=Standard, 1=VIP, 2=IMAX): ");
    int typeNumber = int.Parse(Console.ReadLine() ?? "0");
    TicketType type = (TicketType)typeNumber;

    Console.Write("Seat row: ");
    char seatRow = Console.ReadLine()?[0] ?? 'A';

    Console.Write("Seat number: ");
    int seatNumber = int.Parse(Console.ReadLine() ?? "0");

    Console.Write("Price: ");
    double price = double.Parse(Console.ReadLine() ?? "0");

    Ticket ticket = new Ticket(movieName, type, seatRow, seatNumber, price);
    cinema.AddTicket(ticket);
}
#endregion

#region b
Console.WriteLine("\n============ All Tickets ============\n");

for (int i = 0; i < 3; i++)
    cinema[i]!.PrintTicket();
#endregion

#region c
Console.WriteLine("\n============ Search by Movie ============");
Console.Write("Enter movie name to search: ");
string searchMovie = Console.ReadLine() ?? string.Empty;
Ticket? foundTicket = cinema[searchMovie];
if (foundTicket != null)
{
    Console.WriteLine("Found : ");
    foundTicket.PrintTicket();
}
else
    Console.WriteLine("Not Found");
#endregion

#region d, e, f
Console.WriteLine("\n============ Statistics ============");
Console.WriteLine($"Total Tickets Sold: {Ticket.GetTotalTicketsSold()}\n");
Console.WriteLine(BookingHelper.GenerateBookingReference());
Console.WriteLine(BookingHelper.GenerateBookingReference());
Console.WriteLine($"\nGroup Discount (5 tickets x 80 EGP): {BookingHelper.CalcGroupDiscount(5, 80)} EGP (10% applied)");  
#endregion
#endregion