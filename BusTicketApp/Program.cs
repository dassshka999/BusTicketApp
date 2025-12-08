using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace BusTicketApp
{
    class Program
    {
        // делегат для обратного вызова при регистрации
        public delegate void RegistrationHandler(Passenger p);
        public static event RegistrationHandler OnRegistered;

        static string XmlPath = "buses.xml";
        static string RegPath = "registrations.txt";

        static List<BusRoute> routes = new List<BusRoute>();
        static List<Passenger> passengers = new List<Passenger>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            LoadRoutesFromXml();
            LoadPassengers();

            // подпишемся на событие (делегат)
            OnRegistered += p =>
            {
                Console.WriteLine($"[Событие] Регистрация подтверждена: {p.FullName}, {p.TravelDate:yyyy-MM-dd} на '{p.RouteName}'");
            };

            ShowMainMenu();
        }

        static void ShowMainMenu()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("=== Автобусная регистрация ===");
                Console.WriteLine("1. Показать маршруты и места");
                Console.WriteLine("2. Зарегистрироваться");
                Console.WriteLine("3. Отменить регистрацию");
                Console.WriteLine("4. Показать всех зарегистрировавшихся");
                Console.WriteLine("5. Сохранить XML и выйти");
                Console.Write("Выберите пункт: ");
                var key = Console.ReadLine();
                Console.WriteLine();
                switch (key)
                {
                    case "1": ShowRoutes(); break;
                    case "2": RegisterFlow(); break;
                    case "3": CancelFlow(); break;
                    case "4": ShowAllRegistrations(); break;
                    case "5": SaveRoutesToXml(); Console.WriteLine("Сохранено. Выход."); return;
                    default: Console.WriteLine("Неверный выбор."); break;
                }
            }
        }

        #region XML load/save

        static void LoadRoutesFromXml()
        {
            routes.Clear();
            if (!File.Exists(XmlPath))
            {
                Console.WriteLine($"Файл {XmlPath} не найден. Создайте XML с именем '{XmlPath}' рядом с программой.");
                return;
            }

            var doc = XDocument.Load(XmlPath);
            var routeElems = doc.Root.Elements("Route");
            foreach (var r in routeElems)
            {
                int id = int.Parse(r.Attribute("id").Value);
                string name = r.Attribute("name").Value;
                var schedule = new Dictionary<DateTime, int>();
                var days = r.Element("Schedule")?.Elements("Day") ?? Enumerable.Empty<XElement>();
                foreach (var d in days)
                {
                    var date = DateTime.Parse(d.Attribute("date").Value).Date;
                    var seats = int.Parse(d.Attribute("seats").Value);
                    schedule[date] = seats;
                }
                var route = BusRoute.CreateWithSchedule(id, name, schedule);
                routes.Add(route);
            }

            Console.WriteLine($"Загружено маршрутов: {routes.Count}");
        }

        static void SaveRoutesToXml()
        {
            var doc = new XDocument(new XElement("Routes",
                routes.Select(r =>
                    new XElement("Route",
                        new XAttribute("id", r.Id),
                        new XAttribute("name", r.RouteName),
                        new XElement("Schedule",
                            r.GetSchedule().OrderBy(k => k.Key)
                             .Select(kv => new XElement("Day",
                                new XAttribute("date", kv.Key.ToString("yyyy-MM-dd")),
                                new XAttribute("seats", kv.Value)
                             ))
                        )
                    )
                )
            ));

            doc.Save(XmlPath);
            Console.WriteLine($"XML сохранён в {XmlPath}");
        }

        #endregion

        #region passengers load/save (registrations.txt)

        static void LoadPassengers()
        {
            passengers.Clear();
            if (!File.Exists(RegPath)) return;
            var lines = File.ReadAllLines(RegPath);
            foreach (var L in lines)
            {
                var p = Passenger.FromString(L);
                if (p != null) passengers.Add(p);
            }
            Console.WriteLine($"Загружено зарегистрированных пассажиров: {passengers.Count}");
        }

        static void SavePassengers()
        {
            // Запишем коллекцию в файл, используя LINQ to Objects (пример: отсортируем по дате и маршруту)
            var lines = passengers
                .OrderBy(p => p.TravelDate)
                .ThenBy(p => p.RouteId)
                .Select(p => p.ToString())
                .ToArray();
            File.WriteAllLines(RegPath, lines);
        }

        #endregion

        static void ShowRoutes()
        {
            foreach (var r in routes)
            {
                r.DisplayInfo();
            }
        }

        static void RegisterFlow()
        {
            if (!routes.Any()) { Console.WriteLine("Маршрутов нет."); return; }

            Console.WriteLine("Выберите маршрут по ID:");
            foreach (var r in routes) Console.WriteLine($"  {r.Id}. {r.RouteName}");
            Console.Write("ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Неправильный ID.");
                return;
            }

            var route = routes.FirstOrDefault(x => x.Id == id);
            if (route == null) { Console.WriteLine("Маршрут не найден."); return; }

            var availDates = route.GetAvailableDates().OrderBy(d => d).ToList();
            if (!availDates.Any()) { Console.WriteLine("Нет доступных дат с местами для этого маршрута."); return; }

            Console.WriteLine("Доступные даты:");
            for (int i = 0; i < availDates.Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {availDates[i]:yyyy-MM-dd} ({route.GetAvailableSeats(availDates[i])} мест)");
            }
            Console.Write("Выберите дату (номер): ");
            if (!int.TryParse(Console.ReadLine(), out int idx) || idx < 1 || idx > availDates.Count)
            {
                Console.WriteLine("Неверный выбор даты.");
                return;
            }

            var date = availDates[idx - 1];

            // Ввод данных пассажира
            Console.Write("ФИО: ");
            var fio = Console.ReadLine();
            if (!fio.IsValidFullName()) { Console.WriteLine("Неверный формат ФИО."); return; }

            Console.Write("Телефон: ");
            var phone = Console.ReadLine();
            if (!phone.IsValidPhone()) { Console.WriteLine("Неверный телефон."); return; }

            Console.Write("Серия и номер паспорта: ");
            var passport = Console.ReadLine();
            if (!passport.IsValidPassport()) { Console.WriteLine("Неверный формат паспорта."); return; }

            // Подтверждение
            Console.WriteLine();
            Console.WriteLine("Проверьте данные:");
            Console.WriteLine($"  Маршрут: {route.RouteName}");
            Console.WriteLine($"  Дата: {date:yyyy-MM-dd}");
            Console.WriteLine($"  ФИО: {fio}");
            Console.WriteLine($"  Телефон: {phone}");
            Console.WriteLine($"  Паспорт: {passport}");
            Console.Write("Подтвердить регистрацию? (y/n): ");
            var conf = Console.ReadLine();
            if (conf?.ToLower() != "y")
            {
                Console.WriteLine("Отменено пользователем.");
                return;
            }

            // Резервируем место
            if (!route.ReserveSeat(date))
            {
                Console.WriteLine("Не удалось зарезервировать место — возможно уже нет свободных мест.");
                return;
            }

            // Создаём запись пассажира и сохраняем
            var pas = new Passenger
            {
                FullName = fio,
                Phone = phone,
                Passport = passport.Replace(" ", ""),
                RouteId = route.Id,
                RouteName = route.RouteName,
                TravelDate = date,
                RegisteredAt = DateTime.UtcNow
            };
            passengers.Add(pas);
            SavePassengers();

            // Сохраним изменения в XML сразу
            SaveRoutesToXml();

            // вызов делегата/события
            OnRegistered?.Invoke(pas);

            Console.WriteLine("Регистрация успешна. Данные сохранены.");
        }

        static void CancelFlow()
        {
            Console.WriteLine("Отмена регистрации. Введите серию и номер паспорта зарегистрированного пассажира:");
            var passport = Console.ReadLine()?.Replace(" ", "");
            if (string.IsNullOrWhiteSpace(passport))
            {
                Console.WriteLine("Паспорт не указан.");
                return;
            }

            // ищем последнюю запись с таким паспортом
            var match = passengers.LastOrDefault(p => p.Passport.Equals(passport, StringComparison.OrdinalIgnoreCase));
            if (match == null)
            {
                Console.WriteLine("Запись не найдена.");
                return;
            }

            Console.WriteLine($"Найдена запись: {match.FullName}, маршрут '{match.RouteName}', дата {match.TravelDate:yyyy-MM-dd}");
            Console.Write("Подтвердить отмену? (y/n): ");
            var c = Console.ReadLine();
            if (c?.ToLower() != "y") { Console.WriteLine("Отмена отмены."); return; }

            // увеличиваем место в маршруте
            var route = routes.FirstOrDefault(r => r.Id == match.RouteId);
            if (route != null)
            {
                route.CancelReservation(match.TravelDate);
                SaveRoutesToXml();
            }

            // удаляем пассажира из коллекции (удаляем только найденную запись)
            passengers.Remove(match);
            SavePassengers();

            Console.WriteLine("Регистрация отменёна и место возвращено.");
        }

        static void ShowAllRegistrations()
        {
            if (!passengers.Any())
            {
                Console.WriteLine("Нет зарегистрированных пассажиров.");
                return;
            }

            Console.WriteLine("=== Список зарегистрированных пассажиров ===");
            // используем LINQ to Objects для вывода сгруппированных по маршруту/дате
            var grouped = passengers
                .OrderBy(p => p.RouteName)
                .ThenBy(p => p.TravelDate)
                .GroupBy(p => new { p.RouteName, p.TravelDate });

            foreach (var g in grouped)
            {
                Console.WriteLine($"\nМаршрут: {g.Key.RouteName} — Дата: {g.Key.TravelDate:yyyy-MM-dd} (всего {g.Count()})");
                foreach (var p in g)
                {
                    Console.WriteLine($"  {p.FullName} | {p.Phone} | {p.Passport} | зарег.: {p.RegisteredAt:yyyy-MM-dd HH:mm}");
                }
            }

            Console.WriteLine($"\nПолный файл регистраций: {Path.GetFullPath(RegPath)}");
        }
    }
}
