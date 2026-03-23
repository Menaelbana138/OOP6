namespace OOP6;

public class StandardTicket : Ticket
{
    public string Seat { get; }

    public StandardTicket(string movieTitle, double basePrice, string seat)
        : base(movieTitle, basePrice)
    {
        Seat = seat;
    }

    public override double CalculateFinalPrice() => ApplyTax(BasePrice);

    public override string GetCategoryName() => "Standard";

    public override string GetExtraInfo() => $"Seat: {Seat}";
}
