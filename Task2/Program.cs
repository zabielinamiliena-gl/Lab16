using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AirportScheduleDraft
{
    public static class Logger
    {
        private static int _minutesOffset = 0;

        public static void Log(string source, string message)
        {
            string timestamp = TimeSpan.FromMinutes(480 + _minutesOffset).ToString(@"hh\:mm");
            _minutesOffset += 5;
            Console.WriteLine($"[{timestamp}] [{source}] {message}");
        }
    }

    public sealed class FlightEntry
    {
        public string FlightNumber { get; }
        public string DepartureTime { get; }
        public string Gate { get; }
        public string Runway { get; }

        public FlightEntry(string flightNumber, string departureTime, string gate, string runway)
        {
            FlightNumber = flightNumber;
            DepartureTime = departureTime;
            Gate = gate;
            Runway = runway;
        }

        public FlightEntry Clone() => new FlightEntry(FlightNumber, DepartureTime, Gate, Runway);

        public override string ToString() => $"{FlightNumber} ({DepartureTime}, вихід {Gate}, смуга {Runway})";
    }

    public sealed class ScheduleMemento
    {
        public string VersionName { get; }
        private readonly List<FlightEntry> _flightsSnapshot;

        internal ScheduleMemento(string versionName, IEnumerable<FlightEntry> flights)
        {
            VersionName = versionName;
            _flightsSnapshot = flights.Select(f => f.Clone()).ToList();
        }

        internal List<FlightEntry> GetFlightsCopy() => _flightsSnapshot.Select(f => f.Clone()).ToList();
    }

    public class FlightSchedule
    {
        public string ScheduleDate { get; }
        private List<FlightEntry> _flights = new List<FlightEntry>();

        public FlightSchedule(string scheduleDate)
        {
            ScheduleDate = scheduleDate;
            Logger.Log("FlightSchedule", $"Створено порожній розклад на {ScheduleDate}.");
        }

        public void AddFlight(string flightNumber, string departureTime, string gate, string runway)
        {
            string before = DescribeSchedule();
            _flights.Add(new FlightEntry(flightNumber, departureTime, gate, runway));
            Logger.Log("FlightSchedule", $"Додано рейс {flightNumber}. ДО: [{before}] -> ПІСЛЯ: [{DescribeSchedule()}]");
        }

        public void UpdateFlight(string flightNumber, string newTime, string newGate, string newRunway)
        {
            string before = DescribeSchedule();
            int idx = _flights.FindIndex(f => f.FlightNumber == flightNumber);
            if (idx == -1)
                throw new InvalidOperationException($"Рейс {flightNumber} не знайдено.");

            _flights[idx] = new FlightEntry(flightNumber, newTime, newGate, newRunway);
            Logger.Log("FlightSchedule", $"Оновлено рейс {flightNumber}. ДО: [{before}] -> ПІСЛЯ: [{DescribeSchedule()}]");
        }

        public ScheduleMemento Save(string versionName)
        {
            Logger.Log("FlightSchedule", $"Збережено варіант розкладу '{versionName}'. Стан: [{DescribeSchedule()}]");
            return new ScheduleMemento(versionName, _flights);
        }

        public void Restore(ScheduleMemento memento)
        {
            string before = DescribeSchedule();
            _flights = memento.GetFlightsCopy();
            Logger.Log("FlightSchedule", $"Відновлено варіант '{memento.VersionName}'. ДО: [{before}] -> ПІСЛЯ: [{DescribeSchedule()}]");
        }

        public string DescribeSchedule() =>
            _flights.Count == 0 ? "<порожньо>" : string.Join("; ", _flights);
    }

    public class ScheduleHistory
    {
        private readonly Dictionary<string, ScheduleMemento> _savedVersions = new Dictionary<string, ScheduleMemento>();

        public void SaveVersion(ScheduleMemento memento)
        {
            _savedVersions[memento.VersionName] = memento;
            Logger.Log("ScheduleHistory", $"Знімок '{memento.VersionName}' записано в історію (всього варіантів: {_savedVersions.Count}).");
        }

        public ScheduleMemento GetVersion(string versionName)
        {
            if (!_savedVersions.TryGetValue(versionName, out var memento))
                throw new KeyNotFoundException($"Варіант розкладу '{versionName}' не знайдено в історії.");

            Logger.Log("ScheduleHistory", $"Видано знімок '{versionName}' для відновлення.");
            return memento;
        }
    }

    public class Program
    {
        public static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            RunTask2Scenario();
        }

        public static void RunTask2Scenario()
        {

            var history = new ScheduleHistory();
            var schedule = new FlightSchedule("30.11.2026");

            schedule.AddFlight("PS-101", "08:00", "A1", "ЗПС-01L");
            schedule.AddFlight("PS-204", "09:15", "A3", "ЗПС-01L");
            schedule.AddFlight("LH-1491", "10:30", "B2", "ЗПС-02R");
            schedule.AddFlight("LO-752", "11:45", "B5", "ЗПС-02R");

            history.SaveVersion(schedule.Save("базовий"));

            schedule.UpdateFlight("PS-101", "08:20", "A2", "ЗПС-01L");
            schedule.UpdateFlight("PS-204", "08:50", "A4", "ЗПС-02R");

            history.SaveVersion(schedule.Save("ранковий пік"));

            schedule.UpdateFlight("LH-1491", "13:00", "C1", "ЗПС-01L");
            schedule.UpdateFlight("LO-752", "14:10", "C2", "ЗПС-01L");
            Logger.Log("Dispatcher", $"Поточний чернетковий розклад після експериментальних змін: {schedule.DescribeSchedule()}");

            schedule.Restore(history.GetVersion("базовий"));
            Logger.Log("Dispatcher", $"Перевірка розкладу після відновлення 'базовий': {schedule.DescribeSchedule()}");

            schedule.Restore(history.GetVersion("ранковий пік"));
            Logger.Log("Dispatcher", $"Перевірка розкладу після відновлення 'ранковий пік': {schedule.DescribeSchedule()}");

        }
    }
}