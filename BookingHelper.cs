using System.Diagnostics.Metrics;

namespace oop2;

internal static class BookingHelper
{
    private static int _counter = 0;

    public static double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)
         => numberOfTickets >= 5 ? numberOfTickets * pricePerTicket * 0.9 : numberOfTickets * pricePerTicket;

    public static string GenerateBookingReference() => $"Bk-{++_counter}";
}
