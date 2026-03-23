namespace OOP6;

public partial class Cinema
{
    public void AddTicket(Ticket ticket)
    {
        if (!_isOpen)
            throw new InvalidOperationException("Cinema is not open.");
        _tickets.Add(ticket);
    }

    public IReadOnlyList<Ticket> Tickets => _tickets;
}
