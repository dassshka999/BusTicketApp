using System;

namespace BusTicketApp
{
    // Ѕазовый класс транспортного средства / маршрута
    public abstract class Transport
    {
        protected int _id;
        protected string _routeName;

        public int Id => _id;
        public string RouteName => _routeName;

        public Transport(int id, string routeName)
        {
            _id = id;
            _routeName = routeName;
        }

        // виртуальный метод Ч вывести информацию
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"[{_id}] {_routeName}");
        }

        // виртуальный метод Ч вернуть кол-во доступных мест на дату
        public virtual int GetAvailableSeats(DateTime date)
        {
            return 0;
        }

        // абстрактный метод резервировани€ (пусть дочерний реализует)
        public abstract bool ReserveSeat(DateTime date);

        // абстрактный метод отмены резерва
        public abstract bool CancelReservation(DateTime date);
    }
}
