// Assignment 06 — Part 01 (theory, short)
// Q1: Abstraction = hide complexity, expose a simple “what”; encapsulation = hide state/implementation behind controlled access. Example: ATM — simple buttons (abstraction); balance/keys not directly reachable (encapsulation).
// Q2: Abstract class vs interface — (1) abstract class can have fields & implemented members; (2) single base class vs many interfaces; (3) access modifiers differ; (4) abstract class may have constructors. Use abstract class for shared behavior/state; interface for capability contracts only.
// Q3: (a) new Appliance(...) invalid — type is abstract. (b) PowerConsumption abstract (no sensible default); Status virtual (default “Standby”, overridable); Label concrete (same rule for all). (c) Toaster.Status() → “Standby” (uses base virtual).
// Q4: (a) partial class = one type split across files for organization. (b) partial method — if body removed, still compiles; call is a no-op. (c) extension = static in static class, first param `this Type`; rules: static class, static method, `this` on extended type. (d) Prints log “result = 20” then “$20.00”.

using OOP6;

var cinema = new Cinema();
cinema.Open();

// Ticket t = new Ticket("Test", 100);  // ERROR: Cannot create instance of abstract type 'Ticket'

var standard = new StandardTicket("Inception", 80, "A5");
var vip = new VIPTicket("Avengers", 200, loungeAccess: true, serviceFee: 50);
var imax = new IMAXTicket("Dune", 130, is3D: true);

standard.Book();
vip.Book();
imax.Book();

cinema.AddTicket(standard);
cinema.AddTicket(vip);
cinema.AddTicket(imax);

cinema.PrintAllTickets();

Ticket[] allTickets = [standard, vip, imax];

Console.WriteLine("--- Polymorphism: Final Price per Ticket ---");
foreach (Ticket t in allTickets)
    Console.WriteLine($"{t.GetType().Name} => Final Price: {t.CalculateFinalPrice():F2}");

Console.WriteLine("--- Extension Method: Receipt ---");
Console.WriteLine(vip.ToReceiptString());

Console.WriteLine("--- Extension Method: Total Revenue ---");
Console.WriteLine($"Total Revenue: {allTickets.TotalRevenue():F2}");

cinema.Close();
