using APIClients.Models;

namespace APIClients.TestData
{
    public static class BookingTestData
    {
        public static Booking GetValidBooking()
        {
            return new Booking
            {
                FirstName = "Omowunmi",
                LastName = "Afolabi",
                TotalPrice = 111,
                DepositPaid = true,
                BookingDates = new BookingDates
                {
                    CheckIn = "2022-01-01",
                    CheckOut = "2023-01-01"
                },
                AdditionalNeeds = "Lunch"
            };
        }
    }
}
