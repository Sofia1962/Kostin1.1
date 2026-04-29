using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kostin1._1
{
    public enum ReservationStatus
    {
        Активно,
        Отменено,
        Завершено
    }

    public class Reservation
    {
        public string CustomerName { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public ReservationStatus Status { get; set; }

        public Reservation(string customerName, DateTime startTime, DateTime endTime)
        {
            // Проверка на null
            if (customerName == null)
            {
                throw new ArgumentNullException(nameof(customerName));
            }

            // Проверка на пустую строку или только пробелы
            if (string.IsNullOrWhiteSpace(customerName))
            {
                throw new ArgumentException("Имя клиента не может быть пустым", nameof(customerName));
            }

            // Валидация времени
            if (startTime >= endTime)
            {
                throw new ArgumentException("Время начала должно быть раньше времени окончания", nameof(startTime));
            }

            CustomerName = customerName;
            StartTime = startTime;
            EndTime = endTime;
            Status = ReservationStatus.Активно;
        }

        public void UpdateStatus(ReservationStatus newStatus)
        {
            Status = newStatus;
        }
    }
}
