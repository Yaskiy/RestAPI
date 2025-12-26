namespace APIClients.Models
{
    public class BookingResponse
    {
        public int BookingId { get; set; }
        public Booking? Booking { get; set; }
    }

    public class Booking
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public int TotalPrice { get; set; }
        public bool DepositPaid { get; set; }
        public BookingDates? BookingDates { get; set; }
        public string? AdditionalNeeds { get; set; }
    }

    public class BookingDates
    {
        public string? CheckIn { get; set; }
        public string? CheckOut { get; set; }
    }
}
