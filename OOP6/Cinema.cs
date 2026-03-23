namespace OOP6;

public partial class Cinema
{
    private readonly List<Ticket> _tickets = new();
    private bool _isOpen;

    public void Open()
    {
        _isOpen = true;
        Console.WriteLine("=== Cinema Opened ===");
        Console.WriteLine("Projector ON");
    }

    public void Close()
    {
        Console.WriteLine("Projector OFF");
        Console.WriteLine("=== Cinema Closed ===");
        _isOpen = false;
    }

    public bool IsOpen => _isOpen;
}
