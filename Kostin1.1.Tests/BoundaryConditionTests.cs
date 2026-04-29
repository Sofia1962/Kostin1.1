using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;

namespace Kostin1._1.Tests
{
    [TestClass]
    public class BoundaryConditionTests
    {
        private string _testFile = "reservations.txt";

        [TestInitialize]
        public void SetUp()
        {
            if (File.Exists(_testFile))
            {
                File.Delete(_testFile);
            }
        }

        [TestCleanup]
        public void TearDown()
        {
            if (File.Exists(_testFile))
            {
                File.Delete(_testFile);
            }
        }

        [TestMethod]
        public void Reservation_WithVeryLongCustomerName_AcceptsName()
        {
            // Arrange
            string longName = new string('A', 1000);
            DateTime startTime = DateTime.Now.AddHours(1);
            DateTime endTime = DateTime.Now.AddHours(2);

            // Act
            var reservation = new Reservation(longName, startTime, endTime);

            // Assert
            Assert.AreEqual(longName, reservation.CustomerName);
        }

        [TestMethod]
        public void Reservation_WithSpecialCharactersInName_AcceptsName()
        {
            // Arrange
            string specialName = "Иванов И.И. (VIP) <test@email.com>";
            DateTime startTime = DateTime.Now.AddHours(1);
            DateTime endTime = DateTime.Now.AddHours(2);

            // Act
            var reservation = new Reservation(specialName, startTime, endTime);

            // Assert
            Assert.AreEqual(specialName, reservation.CustomerName);
        }

        [TestMethod]
        public void Reservation_WithMinimumTimeDifference_CreatedSuccessfully()
        {
            // Arrange
            DateTime startTime = DateTime.Now;
            DateTime endTime = startTime.AddMinutes(1);

            // Act
            var reservation = new Reservation("Тест", startTime, endTime);

            // Assert
            Assert.AreEqual(startTime, reservation.StartTime);
            Assert.AreEqual(endTime, reservation.EndTime);
        }

        [TestMethod]
        public void Reservation_WithLargeTimeDifference_CreatedSuccessfully()
        {
            // Arrange
            DateTime startTime = DateTime.Now;
            DateTime endTime = startTime.AddDays(30);

            // Act
            var reservation = new Reservation("Тест", startTime, endTime);

            // Assert
            Assert.AreEqual(startTime, reservation.StartTime);
            Assert.AreEqual(endTime, reservation.EndTime);
        }

        [TestMethod]
        public void Manager_AddMultipleReservations_AllSaved()
        {
            // Arrange
            var manager = new ReservationManager();
            int count = 100;

            // Act
            for (int i = 0; i < count; i++)
            {
                manager.AddReservation(new Reservation(
                    $"Клиент {i}",
                    DateTime.Now.AddHours(i),
                    DateTime.Now.AddHours(i + 1)));
            }

            // Assert
            Assert.AreEqual(count, manager.Reservations.Count);
        }

        [TestMethod]
        public void Reservation_StatusCycle_ActiveToCancelledToCompleted()
        {
            // Arrange
            var reservation = new Reservation("Тест",
                DateTime.Now.AddHours(1), DateTime.Now.AddHours(2));

            // Act & Assert
            Assert.AreEqual(ReservationStatus.Активно, reservation.Status);

            reservation.UpdateStatus(ReservationStatus.Отменено);
            Assert.AreEqual(ReservationStatus.Отменено, reservation.Status);

            reservation.UpdateStatus(ReservationStatus.Завершено);
            Assert.AreEqual(ReservationStatus.Завершено, reservation.Status);
        }

        [TestMethod]
        public void Reservation_WithWhitespaceOnlyName_ThrowsException()
        {
            // Arrange
            string whitespaceName = "   ";
            DateTime startTime = DateTime.Now.AddHours(1);
            DateTime endTime = DateTime.Now.AddHours(2);

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() =>
                new Reservation(whitespaceName, startTime, endTime));
        }

        [TestMethod]
        public void Manager_RemoveNonExistentReservation_DoesNotThrow()
        {
            // Arrange
            var manager = new ReservationManager();
            var reservation = new Reservation("Тест",
                DateTime.Now.AddHours(1), DateTime.Now.AddHours(2));

            // Act & Assert - не должно выбрасывать исключение
            manager.RemoveReservation(reservation);
            Assert.AreEqual(0, manager.Reservations.Count);
        }
    }
}