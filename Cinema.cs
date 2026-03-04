namespace oop2;

internal class Cinema
{
    private Ticket[] _tickets = new Ticket[20];

    public Ticket? this[int index]
    {
        get
        {
            if (index >= 0 && index < _tickets.Length)
                return _tickets[index];
            return null;
        }
        set
        {
            if (index >= 0 && index < _tickets.Length)
                _tickets[index] = value!;
        }
    }

    public Ticket? this[string movieName]
    {
        get
        {
            foreach (var ticket in _tickets)
            {
                if (ticket.MovieName == movieName)
                    return ticket;
            }
            return null;
        }
    }

    public bool AddTicket(Ticket ticket)
    {
        for (int i = 0; i < _tickets.Length; i++)
        {
            if (_tickets[i] == null)
            {
                _tickets[i] = ticket;
                return true;
            }
        }

        return false;
    }
}
