using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Linq;

namespace Kostin1._1.Tests
{
    [TestClass]
    public class ReservationManagerTests
    {
        private ReservationManager _manager;
        private string _testFile = "reservations.txt";

        [TestInitialize]
        public void SetUp()
        {
            // Удаляем файл перед каждым тестом для чистоты
            if (File.Exists(_testFile))
            {
                File.Delete(_testFile);
            }
            _manager = new ReservationManager();
        }

        [TestCleanup]
        public void TearDown()
        {
            // Очищаем файл после каждого теста
            if (File.Exists(_testFile))
            {
                File.Delete(_testFile);
            }
        }

        [TestMethod]
        public void AddReservation_WhenValidReservation_AddsToList()
        {
            // Arrange
            var reservation = new Reservation("Иван Иванов",
                DateTime.Now.AddHours(1), DateTime.Now.AddHours(2));
            int initialCount = _manager.Reservations.Count;

            // Act
            _manager.AddReservation(reservation);

            // Assert
            Assert.AreEqual(initialCount + 1, _manager.Reservations.Count);
            Assert.IsTrue(_manager.Reservations.Contains(reservation));
        }

        [TestMethod]
        public void AddReservation_SavesToFile_FileExists()
        {
            // Arrange
            var reservation = new Reservation("Тест Клиент",
                DateTime.Now.AddHours(1), DateTime.Now.AddHours(2));

            // Act
            _manager.AddReservation(reservation);

            // Assert
            Assert.IsTrue(File.Exists(_testFile));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void AddReservation_WhenNull_ThrowsArgumentNullException()
        {
            // Act
            _manager.AddReservation(null);
        }

        [TestMethod]
        public void RemoveReservation_WhenValidReservation_RemovesFromList()
        {
            // Arrange
            var reservation = new Reservation("Удалить",
                DateTime.Now.AddHours(1), DateTime.Now.AddHours(2));
            _manager.AddReservation(reservation);
            int initialCount = _manager.Reservations.Count;

            // Act
            _manager.RemoveReservation(reservation);

            // Assert
            Assert.AreEqual(initialCount - 1, _manager.Reservations.Count);
            Assert.IsFalse(_manager.Reservations.Contains(reservation));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void RemoveReservation_WhenNull_ThrowsArgumentNullException()
        {
            // Act
            _manager.RemoveReservation(null);
        }

        [TestMethod]
        public void UpdateReservationStatus_WhenValid_UpdatesStatus()
        {
            // Arrange
            var reservation = new Reservation("Тест",
                DateTime.Now.AddHours(1), DateTime.Now.AddHours(2));
            _manager.AddReservation(reservation);

            // Act
            _manager.UpdateReservationStatus(reservation, ReservationStatus.Отменено);

            // Assert
            Assert.AreEqual(ReservationStatus.Отменено, reservation.Status);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void UpdateReservationStatus_WhenNullReservation_ThrowsArgumentNullException()
        {
            // Act
            _manager.UpdateReservationStatus(null, ReservationStatus.Отменено);
        }

        [TestMethod]
        public void LoadReservations_WhenFileExists_LoadsCorrectly()
        {
            // Arrange
            var reservation = new Reservation("Загрузка Тест",
                new DateTime(2026, 4, 29, 10, 0, 0),
                new DateTime(2026, 4, 29, 11, 0, 0));
            reservation.UpdateStatus(ReservationStatus.Завершено);
            _manager.AddReservation(reservation);

            // Создаем новый менеджер для проверки загрузки
            var newManager = new ReservationManager();

            // Assert
            Assert.AreEqual(1, newManager.Reservations.Count);
            Assert.AreEqual("Загрузка Тест", newManager.Reservations[0].CustomerName);
            Assert.AreEqual(ReservationStatus.Завершено, newManager.Reservations[0].Status);
        }

        [TestMethod]
        public void Reservations_InitiallyEmpty_ReturnsEmptyList()
        {
            // Arrange & Act
            var manager = new ReservationManager();

            // Assert
            Assert.AreEqual(0, manager.Reservations.Count);
        }
    }
}