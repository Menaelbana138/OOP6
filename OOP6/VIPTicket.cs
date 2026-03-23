namespace OOP6;

public class VIPTicket : Ticket
{
    public bool LoungeAccess { get; }
    public double ServiceFee { get; }

    public VIPTicket(string movieTitle, double basePrice, bool loungeAccess, double serviceFee)
        : base(movieTitle, basePrice)
    {
        LoungeAccess = loungeAccess;
        ServiceFee = serviceFee;
    }

    public override double CalculateFinalPrice() => ApplyTax(BasePrice + ServiceFee);

    public override string GetCategoryName() => "VIP";

    public override string GetExtraInfo() =>
        $"Lounge: {(LoungeAccess ? "Yes" : "No")} | Fee: {ServiceFee:F0}";
}
