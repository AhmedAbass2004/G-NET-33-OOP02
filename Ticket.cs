namespace oop2;

enum TicketType
{
    Standard,
    VIP,
    IMAX
}

struct SeatLocatin
{
    public char Row { get; set; }
    public int Number { get; set; }
}

internal class Ticket
{
    #region Costructors
    public Ticket(string movieName) : this(movieName, TicketType.Standard, 'A', 1, 50) { }

    public Ticket(
        string movieName,
        TicketType ticketType,
        char SeatRow,
        int SeatNumber,
        double price
    )
    {
        TicketId = ++_totalCounter; // Increment the static counter for each new ticket
        MovieName = movieName;
        Type = ticketType;
        SeatLocation = new SeatLocatin { Row = SeatRow, Number = SeatNumber };
        Price = price;
    }
    #endregion

    #region Fields
    public int TicketId { get; }
    private string? _movieName;
    private double _price;

    public TicketType Type { get; set; }
    public SeatLocatin SeatLocation { get; set; }

    public string? MovieName
    {
        get => _movieName;
        set
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            _movieName = value;
        }
    }

    public double Price
    {
        get => _price;
        set
        {
            if (value > 0) _price = value; ;
        }
    }

    public double PriceAfterTax => Price * 1.14;
    #endregion

    #region Static Fields & Methods
    private static int _totalCounter = 0;

    public static int GetTotalTicketsSold() => _totalCounter;
    #endregion

    #region Methods
    public void ApplyDiscount(ref double discountAmount)
    {
        if (discountAmount > 0 && discountAmount <= Price)
        {
            Price -= discountAmount;
            discountAmount = 0;
        }
    }

    public void PrintTicket()
    {
        Console.WriteLine(
            $"Ticket #{TicketId} |  {MovieName} | {Type} | Seat: {SeatLocation.Row}-{SeatLocation.Number} | Price: {Price:C} | After Tax: {PriceAfterTax:C}"
        );
    }
    #endregion
}