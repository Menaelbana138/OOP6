namespace OOP6;

/// <summary>Abstract base: every ticket must be a concrete subtype; shared booking behavior + type-specific final price.</summary>
public abstract class Ticket
{
    private const double TaxRate = 0.14;

    public string MovieTitle { get; }
    public double BasePrice { get; }
    public bool IsBooked { get; private set; }

    protected Ticket(string movieTitle, double basePrice)
    {
        MovieTitle = movieTitle;
        BasePrice = basePrice;
    }

    /// <summary>Each ticket type defines how tax and fees apply.</summary>
    public abstract double CalculateFinalPrice();

    /// <summary>Shown in cinema reports (e.g. Standard / VIP / IMAX).</summary>
    public virtual string GetCategoryName() => "Ticket";

    /// <summary>Type-specific fields for the report line.</summary>
    public virtual string GetExtraInfo() => string.Empty;

    public void Book() => IsBooked = true;

    public void Cancel() => IsBooked = false;

    /// <summary>Shared formatting using polymorphic <see cref="CalculateFinalPrice"/>.</summary>
    public string FormatReportLine(int ticketNumber)
    {
        string extra = string.IsNullOrEmpty(GetExtraInfo()) ? string.Empty : $" | {GetExtraInfo()}";
        return $"[Ticket #{ticketNumber}] {MovieTitle} | {GetCategoryName()}{extra} | Price: {BasePrice:F0} | Final: {CalculateFinalPrice():F2} | Booked: {(IsBooked ? "Yes" : "No")}";
    }

    protected static double ApplyTax(double amount) => Math.Round(amount * (1 + TaxRate), 2);
}
