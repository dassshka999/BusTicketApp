using System;
using System.Collections.Generic;

namespace BusTicketApp
{
    // Первая часть partial-класса BusRoute — защищённые поля и свойства
    public partial class BusRoute : Transport
    {
        protected Dictionary<DateTime, int> _seatsByDate; // защищённое поле - доступ по дате

        public IReadOnlyDictionary<DateTime, int> SeatsByDate => _seatsByDate;

        // Конструктор
        public BusRoute(int id, string routeName) : base(id, routeName)
        {
            _seatsByDate = new Dictionary<DateTime, int>();
        }

        // удобный метод получения списка доступных дат
        public IEnumerable<DateTime> GetAvailableDates()
        {
            foreach (var kv in _seatsByDate)
            {
                if (kv.Value > 0) yield return kv.Key;
            }
        }
    }
}
