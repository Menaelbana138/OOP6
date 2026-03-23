namespace OOP6;

public partial class Cinema
{
    public void PrintAllTickets()
    {
        Console.WriteLine("--- All Tickets (from Cinema.Reporting) ---");
        for (int i = 0; i < _tickets.Count; i++)
            Console.WriteLine(_tickets[i].FormatReportLine(i + 1));
    }
}
