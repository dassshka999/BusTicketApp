using System;
using System.Collections.Generic;
using System.Linq;

namespace BusTicketApp
{
    // ¬тора€ часть partial-класса Ч методы, константы, статические члены
    public partial class BusRoute
    {
        //  онстанта Ч максим мест на маршруте (пример, не жЄстко)
        public const int MAX_SEATS_PER_BUS = 60;

        // read-only поле, например тип транспорта
        public readonly string VehicleType = "Bus";

        // статическое поле Ч счЄтчик созданных маршрутов
        private static int _createdRoutes = 0;

        public static int CreatedRoutes => _createdRoutes;

        // статический метод helper
        public static BusRoute CreateWithSchedule(int id, string name, Dictionary<DateTime, int> schedule)
        {
            var r = new BusRoute(id, name);
            foreach (var kv in schedule)
            {
                var seats = Math.Min(kv.Value, MAX_SEATS_PER_BUS);
                r._seatsByDate[kv.Key.Date] = seats;
            }
            _createdRoutes++;
            return r;
        }

        // –еализаци€ виртуальных/абстрактных методов
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"  “ип: {VehicleType}. ƒоступные даты/места:");
            foreach (var kv in _seatsByDate.OrderBy(k => k.Key))
            {
                Console.WriteLine($"    {kv.Key:yyyy-MM-dd}: {kv.Value} мест");
            }
        }

        public override int GetAvailableSeats(DateTime date)
        {
            date = date.Date;
            if (_seatsByDate.TryGetValue(date, out int seats)) return seats;
            return 0;
        }

        // резервируем одно место Ч уменьшаем кол-во мест, возвращаем true если успешно
        public override bool ReserveSeat(DateTime date)
        {
            date = date.Date;
            if (_seatsByDate.TryGetValue(date, out int seats) && seats > 0)
            {
                _seatsByDate[date] = seats - 1;
                return true;
            }
            return false;
        }

        // отмена резерва Ч увеличиваем кол-во мест (но не выше MAX)
        public override bool CancelReservation(DateTime date)
        {
            date = date.Date;
            if (_seatsByDate.TryGetValue(date, out int seats))
            {
                if (seats < MAX_SEATS_PER_BUS)
                {
                    _seatsByDate[date] = seats + 1;
                    return true;
                }
            }
            else
            {
                // если дата не существовала, добавим 1 место
                _seatsByDate[date] = 1;
                return true;
            }
            return false;
        }

        // метод дл€ установки точного числа мест (при загрузке XML)
        public void SetSeatsForDate(DateTime date, int seats)
        {
            _seatsByDate[date.Date] = seats;
        }

        // дл€ сохранени€ назад в XML - получаем пары дата/места
        public IEnumerable<KeyValuePair<DateTime, int>> GetSchedule() => _seatsByDate;
    }
}
