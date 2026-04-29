using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Linq;

namespace Kostin1._1.Tests
{
    [TestClass]
    public class IntegrationTests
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
        public void FullWorkflow_AddUpdateRemove_CompletesSuccessfully()
        {
            // Arrange
            var manager = new ReservationManager();
            var reservation = new Reservation("Интеграционный Тест",
                DateTime.Now.AddHours(1), DateTime.Now.AddHours(2));

            // Act - Добавление
            manager.AddReservation(reservation);
            Assert.AreEqual(1, manager.Reservations.Count);

            // Act - Обновление статуса
            manager.UpdateReservationStatus(reservation, ReservationStatus.Завершено);
            Assert.AreEqual(ReservationStatus.Завершено, reservation.Status);

            // Act - Удаление
            manager.RemoveReservation(reservation);
            Assert.AreEqual(0, manager.Reservations.Count);
        }

        [TestMethod]
        public void Persistence_SaveAndLoad_DataPreserved()
        {
            // Arrange
            var manager1 = new ReservationManager();
            var reservation1 = new Reservation("Сохранение Тест",
                new DateTime(2026, 4, 29, 14, 0, 0),
                new DateTime(2026, 4, 29, 15, 0, 0));
            reservation1.UpdateStatus(ReservationStatus.Отменено);

            // Act - Сохранение
            manager1.AddReservation(reservation1);

            // Act - Загрузка в новый экземпляр
            var manager2 = new ReservationManager();

            // Assert
            Assert.AreEqual(1, manager2.Reservations.Count);
            Assert.AreEqual("Сохранение Тест", manager2.Reservations[0].CustomerName);
            Assert.AreEqual(new DateTime(2026, 4, 29, 14, 0, 0),
                manager2.Reservations[0].StartTime);
            Assert.AreEqual(ReservationStatus.Отменено, manager2.Reservations[0].Status);
        }

        [TestMethod]
        public void MultipleReservations_AllOperations_WorkCorrectly()
        {
            // Arrange
            var manager = new ReservationManager();
            var reservation1 = new Reservation("Клиент 1",
                DateTime.Now.AddHours(1), DateTime.Now.AddHours(2));
            var reservation2 = new Reservation("Клиент 2",
                DateTime.Now.AddHours(3), DateTime.Now.AddHours(4));
            var reservation3 = new Reservation("Клиент 3",
                DateTime.Now.AddHours(5), DateTime.Now.AddHours(6));

            // Act
            manager.AddReservation(reservation1);
            manager.AddReservation(reservation2);
            manager.AddReservation(reservation3);

            // Assert
            Assert.AreEqual(3, manager.Reservations.Count);

            // Act - Удаляем среднее
            manager.RemoveReservation(reservation2);

            // Assert
            Assert.AreEqual(2, manager.Reservations.Count);
            Assert.IsTrue(manager.Reservations.Contains(reservation1));
            Assert.IsFalse(manager.Reservations.Contains(reservation2));
            Assert.IsTrue(manager.Reservations.Contains(reservation3));
        }

        [TestMethod]
        public void FileCorruption_InvalidFormat_SkipsInvalidLines()
        {
            // Arrange - создаем файл с некорректными данными
            File.WriteAllLines(_testFile, new[]
            {
                "Некорректная строка",
                "Только|две|части",
                "Valid|2026-04-29 10:00|2026-04-29 11:00|0"
            });

            // Act
            var manager = new ReservationManager();

            // Assert - должен загрузить только валидную запись
            Assert.AreEqual(1, manager.Reservations.Count);
            Assert.AreEqual("Valid", manager.Reservations[0].CustomerName);
        }
    }
}