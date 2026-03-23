namespace OOP6;

public static class TicketExtensions
{
    public static string ToReceiptString(this Ticket ticket)
    {
        return string.Join(Environment.NewLine,
            "========== RECEIPT ==========",
            $"  Movie    : {ticket.MovieTitle}",
            $"  Type     : {ticket.GetType().Name}",
            $"  Price    : {ticket.BasePrice:F0}",
            $"  Final    : {ticket.CalculateFinalPrice():F2}",
            $"  Status   : {(ticket.IsBooked ? "Booked" : "Not booked")}",
            "=============================");
    }

    public static double TotalRevenue(this Ticket[] tickets)
    {
        double sum = 0;
        foreach (Ticket t in tickets)
        {
            if (t.IsBooked)
                sum += t.CalculateFinalPrice();
        }

        return Math.Round(sum, 2);
    }
}
