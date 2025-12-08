using System;

namespace BusTicketApp
{
    public class Passenger
    {
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Passport { get; set; } // можно хранить как "series number"
        public int RouteId { get; set; }
        public string RouteName { get; set; }
        public DateTime TravelDate { get; set; }
        public DateTime RegisteredAt { get; set; }

        public Passenger() { }

        public override string ToString()
        {
            // CSV-like формат: passport|ФИО|phone|routeId|routeName|date|registeredAt
            return $"{Passport}|{FullName}|{Phone}|{RouteId}|{RouteName}|{TravelDate:yyyy-MM-dd}|{RegisteredAt:O}";
        }

        public static Passenger FromString(string line)
        {
            // parse same format
            var parts = line.Split('|');
            if (parts.Length < 7) return null;
            return new Passenger
            {
                Passport = parts[0],
                FullName = parts[1],
                Phone = parts[2],
                RouteId = int.Parse(parts[3]),
                RouteName = parts[4],
                TravelDate = DateTime.Parse(parts[5]),
                RegisteredAt = DateTime.Parse(parts[6])
            };
        }
    }
}
