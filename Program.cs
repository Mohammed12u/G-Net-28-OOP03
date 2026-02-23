//part one :
//question No.1
/*
 * a) University has Departments. If the university is closed, the departments no longer exist.
➡ Composition
Because the lifetime of Departments depends completely on the University.
 
 * b) Driver uses a Car. The driver does not own the car.
➡ Association
They are related, but neither controls the lifetime of the other.

*c) Dog is an Animal.
➡ Inheritance
"Dog" is a specialized type of "Animal".

*d) Team has Players. If the team is deleted, the players still exist.
➡ Aggregation
The Team contains Players, but they can exist independently.

*e) A method receives a Logger as a parameter and calls it inside the method only.
➡ Dependency
The method temporarily depends on Logger to perform its task.
 */

//question No.2
/*
 * a) Protected field access

✔ A child class in a different assembly can access it only if the child class inherits from the parent.

❌ It cannot be accessed through an object instance from outside the class hierarchy.
for example:
class Parent
{
    protected int x;
}

class Child : Parent
{
    void Test()
    {
        x = 10; // ✔ allowed
    }
}

Parent p = new Parent();
// p.x ❌ NOT allowed
-----------------------------------------------------------
*b) Difference between protected internal and private protected
Modifier	         Accessible In
protected internal	Same assembly OR derived class in another assembly
private protected	Same assembly AND derived class only

🔹 protected internal is more permissive.
🔹 private protected is more restrictive.
-----------------------------------------------------
c) sealed keyword

sealed class → cannot be inherited.

sealed method → cannot be overridden in further derived classes (must already be overriding a virtual method).

Example:
sealed class A {} // cannot inherit

class B
{
    public virtual void Test() {}
}

class C : B
{
    public sealed override void Test() {}
}
----------------------------------------------
d) Can we create object from sealed class?

✔ Yes, you can create objects normally using new.
-----------------------------------------------------
 */
//part tow
//--------------------------
using System;

#region Base Class
public class Ticket
{
    private static int counter = 0;

    public string MovieName { get; set; }

    private decimal price;
    public decimal Price
    {
        get => price;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Price must be greater than 0");
            price = value;
        }
    }

    public int TicketId { get; }

    public decimal PriceAfterTax => Price * 1.14m;

    public Ticket(string movieName, decimal price)
    {
        MovieName = movieName;
        Price = price;
        TicketId = ++counter;
    }

    public static int GetTotalTickets()
    {
        return counter;
    }

    public override string ToString()
    {
        return $"Ticket ID: {TicketId}, Movie: {MovieName}, Price: {PriceAfterTax:C}";
    }
}
#endregion

#region Standard Ticket
public class StandardTicket : Ticket
{
    public string SeatNumber { get; set; }

    public StandardTicket(string movieName, decimal price, string seatNumber)
        : base(movieName, price)
    {
        SeatNumber = seatNumber;
    }

    public override string ToString()
    {
        return base.ToString() + $", Seat: {SeatNumber} (Standard)";
    }
}
#endregion

#region VIP Ticket
public class VIPTicket : Ticket
{
    public bool LoungeAccess { get; set; }
    public decimal ServiceFee { get; } = 50;

    public VIPTicket(string movieName, decimal price, bool loungeAccess)
        : base(movieName, price + 50)
    {
        LoungeAccess = loungeAccess;
    }

    public override string ToString()
    {
        return base.ToString() + $", Lounge Access: {LoungeAccess} (VIP)";
    }
}
#endregion

#region IMAX Ticket
public class IMAXTicket : Ticket
{
    public bool Is3D { get; set; }

    public IMAXTicket(string movieName, decimal price, bool is3D)
        : base(movieName, is3D ? price + 30 : price)
    {
        Is3D = is3D;
    }

    public override string ToString()
    {
        return base.ToString() + $", 3D: {Is3D} (IMAX)";
    }
}
#endregion

#region Composition Class
public sealed class Projector
{
    public void Start() => Console.WriteLine("Projector started.");
    public void Stop() => Console.WriteLine("Projector stopped.");
}
#endregion

#region Cinema
public class Cinema
{
    public string CinemaName { get; set; }

    private Projector projector = new Projector();
    private Ticket[] tickets = new Ticket[20];

    public Cinema(string name)
    {
        CinemaName = name;
    }

    public void AddTicket(Ticket t)
    {
        for (int i = 0; i < tickets.Length; i++)
        {
            if (tickets[i] == null)
            {
                tickets[i] = t;
                return;
            }
        }
        Console.WriteLine("Cinema is full!");
    }

    public void PrintAllTickets()
    {
        foreach (var ticket in tickets)
        {
            if (ticket != null)
                Console.WriteLine(ticket);
        }
    }

    public void OpenCinema()
    {
        Console.WriteLine($"{CinemaName} is now open.");
        projector.Start();
    }

    public void CloseCinema()
    {
        Console.WriteLine($"{CinemaName} is now closed.");
        projector.Stop();
    }
}
#endregion

#region Main
class Program
{
    static void Main()
    {
        Cinema cinema = new Cinema("IMAX Cinema");
        cinema.OpenCinema();

        Ticket t1 = new StandardTicket("Avatar", 100, "A12");
        Ticket t2 = new VIPTicket("Inception", 150, true);
        Ticket t3 = new IMAXTicket("Interstellar", 200, true);

        cinema.AddTicket(t1);
        cinema.AddTicket(t2);
        cinema.AddTicket(t3);

        cinema.PrintAllTickets();

        Console.WriteLine($"Total Tickets Created: {Ticket.GetTotalTickets()}");

        cinema.CloseCinema();
    }
}
#endregion