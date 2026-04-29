using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Kostin1._1.Tests
{
    [TestClass]
    public class ReservationTests
    {
        [TestMethod]
        public void Constructor_WhenValidData_CreatesReservationWithActiveStatus()
        {
            // Arrange
            string customerName = "Иван Иванов";
            DateTime startTime = DateTime.Now.AddHours(1);
            DateTime endTime = DateTime.Now.AddHours(2);

            // Act
            var reservation = new Reservation(customerName, startTime, endTime);

            // Assert
            Assert.AreEqual(customerName, reservation.CustomerName);
            Assert.AreEqual(startTime, reservation.StartTime);
            Assert.AreEqual(endTime, reservation.EndTime);
            Assert.AreEqual(ReservationStatus.Активно, reservation.Status);
        }

        [TestMethod]
        public void UpdateStatus_WhenCalled_ChangesStatusCorrectly()
        {
            // Arrange
            var reservation = new Reservation("Тест", DateTime.Now, DateTime.Now.AddHours(1));

            // Act
            reservation.UpdateStatus(ReservationStatus.Отменено);

            // Assert
            Assert.AreEqual(ReservationStatus.Отменено, reservation.Status);
        }

        [TestMethod]
        public void UpdateStatus_ToCompleted_SetsCompletedStatus()
        {
            // Arrange
            var reservation = new Reservation("Тест", DateTime.Now, DateTime.Now.AddHours(1));

            // Act
            reservation.UpdateStatus(ReservationStatus.Завершено);

            // Assert
            Assert.AreEqual(ReservationStatus.Завершено, reservation.Status);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Constructor_WhenCustomerNameIsNull_ThrowsArgumentNullException()
        {
            // Act
            new Reservation(null, DateTime.Now, DateTime.Now.AddHours(1));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Constructor_WhenCustomerNameIsEmpty_ThrowsArgumentException()
        {
            // Act
            new Reservation("", DateTime.Now, DateTime.Now.AddHours(1));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Constructor_WhenStartTimeEqualToEndTime_ThrowsArgumentException()
        {
            // Arrange
            DateTime sameTime = DateTime.Now;

            // Act
            new Reservation("Тест", sameTime, sameTime);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Constructor_WhenStartTimeAfterEndTime_ThrowsArgumentException()
        {
            // Arrange
            DateTime startTime = DateTime.Now.AddHours(2);
            DateTime endTime = DateTime.Now.AddHours(1);

            // Act
            new Reservation("Тест", startTime, endTime);
        }
    }
}