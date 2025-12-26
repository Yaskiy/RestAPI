using NUnit.Framework;
using APIClients.Context;
using APIClients.Models;
using APIClients.TestData;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace APIClients.Tests
{
    [TestFixture]
    public class AuthenticationTests
    {
        private Context.Context? _context;

        [SetUp]
        public void Setup()
        {
            _context = new Context.Context();
        }

        [Test]
        public void LoginTest_ValidCredentials_ShouldReturnToken()
        {
            // Arrange
            var login = new Dictionary<string, object>
            {
                { "username", "admin" },
                { "password", "password123" }
            };

            string auth = "/auth";

            // Act
            _context!.PostMethod(EnvironmentData.baseurl, auth, login);

            // Assert
            Assert.IsNotEmpty(_context.token, "Token should not be empty after successful login");
            Assert.AreEqual("OK", _context.statuscode, "Status code should be OK (200) for successful login");
        }

        [Test]
        public void CreateBookingTest_ValidBookingData_ShouldReturnBookingId()
        {
            // Arrange
            var bookingData = new Dictionary<string, object>
            {
                { "firstname", "Omowunmi" },
                { "lastname", "Afolabi" },
                { "totalprice", 111 },
                { "depositpaid", true },
                { "bookingdates", new Dictionary<string, string>
                    {
                        { "checkin", "2022-01-01" },
                        { "checkout", "2023-01-01" }
                    }
                },
                { "additionalneeds", "Lunch" }
            };

            string resource = "/booking";

            // Act
            _context!.PostMethod(EnvironmentData.baseurl, resource, bookingData);

            // Assert
            Assert.IsNotEmpty(_context.content, "Response content should not be empty");
            Assert.AreEqual("OK", _context.statuscode, "Status code should be OK (200) for successful booking creation");

            var expectedResult = BookingTestData.GetValidBooking();
            //var expectedData1 = JsonConvert.SerializeObject(expectedResult);
            var actualResult = JsonConvert.DeserializeObject<BookingResponse>(_context.content);
           // var actualResult2 = _context.content;

            Assert.That(actualResult!.Booking!.FirstName!.Equals(expectedResult.FirstName) && 
                actualResult.Booking.LastName!.Equals(expectedResult.LastName), Is.True);
        }
    }
}
