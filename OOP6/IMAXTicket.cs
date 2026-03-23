namespace OOP6;

public class IMAXTicket : Ticket
{
    public bool Is3D { get; }

    public IMAXTicket(string movieTitle, double basePrice, bool is3D)
        : base(movieTitle, basePrice)
    {
        Is3D = is3D;
    }

    public override double CalculateFinalPrice() => ApplyTax(BasePrice);

    public override string GetCategoryName() => "IMAX";

    public override string GetExtraInfo() => $"3D: {(Is3D ? "Yes" : "No")}";
}
