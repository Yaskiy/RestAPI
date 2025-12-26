using Reqnroll;
using NUnit.Framework;
using APIClients.Context;
using APIClients.Models;
using APIClients.TestData;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace APIClients.StepDefinitions
{
    [Binding]
    public class BookingSteps
    {
        private Context.Context _context;
        private Dictionary<string, object> _bookingData;
        private Booking _expectedBooking;
        private Dictionary<string, object> _loginData;
        private int _bookingId;

        public BookingSteps()
        {
            _context = new Context.Context();
            _bookingData = new Dictionary<string, object>();
            _expectedBooking = new Booking();
            _loginData = new Dictionary<string, object>();
        }

        [Given(@"I have booking data with the following details")]
        public void GivenIHaveBookingDataWithTheFollowingDetails(DataTable table)
        {
            var row = table.Rows[0];
            _expectedBooking.FirstName = row["firstname"];
            _expectedBooking.LastName = row["lastname"];
            _expectedBooking.TotalPrice = int.Parse(row["totalprice"]);
            _expectedBooking.DepositPaid = bool.Parse(row["depositpaid"]);
            _expectedBooking.AdditionalNeeds = row["additionalneeds"];
        }

        [Given(@"I have booking dates with the following details")]
        public void GivenIHaveBookingDatesWithTheFollowingDetails(DataTable table)
        {
            var row = table.Rows[0];
            _expectedBooking.BookingDates = new BookingDates
            {
                CheckIn = row["checkin"],
                CheckOut = row["checkout"]
            };
        }

        [Given(@"I have a booking ID of (.*)")]
        public void GivenIHaveABookingIdOf(int bookingId)
        {
            _bookingId = bookingId;
        }

        [When(@"I update the booking via PUT request")]
        public void WhenIUpdateTheBookingViaPUTRequest()
        {
            _bookingData = new Dictionary<string, object>
            {
                { "firstname", _expectedBooking.FirstName },
                { "lastname", _expectedBooking.LastName },
                { "totalprice", _expectedBooking.TotalPrice },
                { "depositpaid", _expectedBooking.DepositPaid },
                { "bookingdates", new Dictionary<string, string>
                    {
                        { "checkin", _expectedBooking.BookingDates!.CheckIn! },
                        { "checkout", _expectedBooking.BookingDates.CheckOut! }
                    }
                },
                { "additionalneeds", _expectedBooking.AdditionalNeeds }
            };

            _context.PuttMethod(EnvironmentData.baseurl, $"/booking/{_bookingId}", _bookingData);
        }

        [Then(@"the booking should be updated successfully")]
        public void ThenTheBookingShouldBeUpdatedSuccessfully()
        {
            Assert.AreEqual("OK", _context.statuscode, "Status code should be OK (200) for successful update");
        }

        [When(@"I post the booking to the API")]
        public void WhenIPostTheBookingToTheAPI()
        {
            _bookingData = new Dictionary<string, object>
            {
                { "firstname", _expectedBooking.FirstName },
                { "lastname", _expectedBooking.LastName },
                { "totalprice", _expectedBooking.TotalPrice },
                { "depositpaid", _expectedBooking.DepositPaid },
                { "bookingdates", new Dictionary<string, string>
                    {
                        { "checkin", _expectedBooking.BookingDates!.CheckIn! },
                        { "checkout", _expectedBooking.BookingDates.CheckOut! }
                    }
                },
                { "additionalneeds", _expectedBooking.AdditionalNeeds }
            };

            _context.PostMethod(EnvironmentData.baseurl, "/booking", _bookingData);
        }

        [Then(@"the booking should be created successfully")]
        public void ThenTheBookingShouldBeCreatedSuccessfully()
        {
            Assert.AreEqual("OK", _context.statuscode, "Status code should be OK (200)");
        }

        [Then(@"the response should contain the booking details")]
        public void ThenTheResponseShouldContainTheBookingDetails()
        {
            Assert.IsNotEmpty(_context.content, "Response content should not be empty");
        }

        [Then(@"firstname should be ""([^""]*)""")]
        public void ThenFirstnameShouldBe(string expectedFirstname)
        {
            Assert.IsNotEmpty(_context.content, "Response content should not be empty");
            var actualResult = JsonConvert.DeserializeObject<BookingResponse>(_context.content);
            
            // If the response is not a BookingResponse, try deserializing as a Booking directly
            if (actualResult?.Booking == null)
            {
                var booking = JsonConvert.DeserializeObject<Booking>(_context.content);
                Assert.IsNotNull(booking, "Deserialized booking should not be null");
                Assert.AreEqual(expectedFirstname, booking.FirstName, "Firstname should match");
            }
            else
            {
                Assert.IsNotNull(actualResult.Booking, "Booking object should not be null");
                Assert.AreEqual(expectedFirstname, actualResult.Booking.FirstName, "Firstname should match");
            }
        }

        [Then(@"lastname should be ""([^""]*)""")]
        public void ThenLastnameShouldBe(string expectedLastname)
        {
            Assert.IsNotEmpty(_context.content, "Response content should not be empty");
            var actualResult = JsonConvert.DeserializeObject<BookingResponse>(_context.content);
            
            // If the response is not a BookingResponse, try deserializing as a Booking directly
            if (actualResult?.Booking == null)
            {
                var booking = JsonConvert.DeserializeObject<Booking>(_context.content);
                Assert.IsNotNull(booking, "Deserialized booking should not be null");
                Assert.AreEqual(expectedLastname, booking.LastName, "Lastname should match");
            }
            else
            {
                Assert.IsNotNull(actualResult.Booking, "Booking object should not be null");
                Assert.AreEqual(expectedLastname, actualResult.Booking.LastName, "Lastname should match");
            }
        }

        [Given(@"I have valid admin credentials")]
        public void GivenIHaveValidAdminCredentials()
        {
            _loginData = new Dictionary<string, object>
            {
                { "username", "admin" },
                { "password", "password123" }
            };
        }

        [When(@"I attempt to login")]
        public void WhenIAttemptToLogin()
        {
            _context.PostMethod(EnvironmentData.baseurl, "/auth", _loginData);
        }

        [Then(@"the login should be successful")]
        public void ThenTheLoginShouldBeSuccessful()
        {
            Assert.AreEqual("OK", _context.statuscode, "Status code should be OK (200)");
        }

        [Then(@"I should receive an authentication token")]
        public void ThenIShouldReceiveAnAuthenticationToken()
        {
            Assert.IsNotEmpty(_context.token, "Token should not be empty");
        }
    }
}
