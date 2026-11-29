using System;
using System.Collections.Generic;
using System.Text;

namespace AirportOperations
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

    public interface IAirportVisitor
    {
        string OperationName { get; }
        void VisitRunway(Runway runway);
        void VisitTerminal(Terminal terminal);
        void VisitJetBridge(JetBridge jetBridge);
        void VisitFuelStorage(FuelStorage fuelStorage);
    }

    public interface IAirportFacility
    {
        string Name { get; }
        string GetStateSummary();
        void Accept(IAirportVisitor visitor);
    }

    public sealed class Runway : IAirportFacility
    {
        public string Name { get; }
        public double LengthMeters { get; }
        public int LightingSystemsCount { get; }
        public bool FireHydrantsChecked { get; set; }
        public decimal LastMaintenanceCost { get; set; }

        public Runway(string name, double lengthMeters, int lightingSystemsCount)
        {
            Name = name;
            LengthMeters = lengthMeters;
            LightingSystemsCount = lightingSystemsCount;
        }

        public string GetStateSummary() =>
            $"{Name} (довжина: {LengthMeters} м, вогні: {LightingSystemsCount} од., вартість обсл.: {LastMaintenanceCost} грн, пожеж. перевірка: {(FireHydrantsChecked ? "пройдено" : "очікує")})";

        public void Accept(IAirportVisitor visitor) => visitor.VisitRunway(this);
    }

    public sealed class Terminal : IAirportFacility
    {
        public string Name { get; }
        public double AreaSqMeters { get; }
        public int GatesCount { get; }
        public bool EvacuationExitsClear { get; set; }
        public decimal LastMaintenanceCost { get; set; }

        public Terminal(string name, double areaSqMeters, int gatesCount)
        {
            Name = name;
            AreaSqMeters = areaSqMeters;
            GatesCount = gatesCount;
        }

        public string GetStateSummary() =>
            $"{Name} (площа: {AreaSqMeters} м², гейтів: {GatesCount}, вартість обсл.: {LastMaintenanceCost} грн, пожеж. перевірка: {(EvacuationExitsClear ? "пройдено" : "очікує")})";

        public void Accept(IAirportVisitor visitor) => visitor.VisitTerminal(this);
    }

    public sealed class JetBridge : IAirportFacility
    {
        public string Name { get; }
        public int OperatingCycles { get; }
        public bool FireSensorsActive { get; set; }
        public decimal LastMaintenanceCost { get; set; }

        public JetBridge(string name, int operatingCycles)
        {
            Name = name;
            OperatingCycles = operatingCycles;
        }

        public string GetStateSummary() =>
            $"{Name} (циклів стикування: {OperatingCycles}, вартість обсл.: {LastMaintenanceCost} грн, пожеж. перевірка: {(FireSensorsActive ? "пройдено" : "очікує")})";

        public void Accept(IAirportVisitor visitor) => visitor.VisitJetBridge(this);
    }

    public sealed class FuelStorage : IAirportFacility
    {
        public string Name { get; }
        public double VolumeTons { get; }
        public bool FoamSystemReady { get; set; }
        public decimal LastMaintenanceCost { get; set; }

        public FuelStorage(string name, double volumeTons)
        {
            Name = name;
            VolumeTons = volumeTons;
        }

        public string GetStateSummary() =>
            $"{Name} (об'єм: {VolumeTons} т, вартість обсл.: {LastMaintenanceCost} грн, пожеж. перевірка: {(FoamSystemReady ? "пройдено" : "очікує")})";

        public void Accept(IAirportVisitor visitor) => visitor.VisitFuelStorage(this);
    }

    public sealed class MaintenanceCostVisitor : IAirportVisitor
    {
        public string OperationName => "Розрахунок вартості обслуговування";
        public decimal TotalCost { get; private set; }

        public void VisitRunway(Runway runway)
        {
            decimal cost = (decimal)runway.LengthMeters * 15m + runway.LightingSystemsCount * 250m;
            runway.LastMaintenanceCost = cost;
            TotalCost += cost;
            Logger.Log("MaintenanceCostVisitor", $"ЗПС '{runway.Name}': {runway.LengthMeters} м * 15 + {runway.LightingSystemsCount} вогнів * 250 = {cost} грн.");
        }

        public void VisitTerminal(Terminal terminal)
        {
            decimal cost = (decimal)terminal.AreaSqMeters * 12m + terminal.GatesCount * 1500m;
            terminal.LastMaintenanceCost = cost;
            TotalCost += cost;
            Logger.Log("MaintenanceCostVisitor", $"Термінал '{terminal.Name}': {terminal.AreaSqMeters} м² * 12 + {terminal.GatesCount} гейтів * 1500 = {cost} грн.");
        }

        public void VisitJetBridge(JetBridge jetBridge)
        {
            decimal cost = 3000m + jetBridge.OperatingCycles * 5m;
            jetBridge.LastMaintenanceCost = cost;
            TotalCost += cost;
            Logger.Log("MaintenanceCostVisitor", $"Телетрап '{jetBridge.Name}': база 3000 + {jetBridge.OperatingCycles} циклів * 5 = {cost} грн.");
        }

        public void VisitFuelStorage(FuelStorage fuelStorage)
        {
            decimal cost = (decimal)fuelStorage.VolumeTons * 40m + 5000m;
            fuelStorage.LastMaintenanceCost = cost;
            TotalCost += cost;
            Logger.Log("MaintenanceCostVisitor", $"Паливне сховище '{fuelStorage.Name}': {fuelStorage.VolumeTons} т * 40 + 5000 = {cost} грн.");
        }
    }

    public sealed class FireSafetyInspectionVisitor : IAirportVisitor
    {
        public string OperationName => "Перевірка пожежної безпеки";
        public int PassedCount { get; private set; }

        public void VisitRunway(Runway runway)
        {
            runway.FireHydrantsChecked = true;
            PassedCount++;
            Logger.Log("FireSafetyVisitor", $"ЗПС '{runway.Name}': гідранти по периметру перевірено, тиск у нормі.");
        }

        public void VisitTerminal(Terminal terminal)
        {
            terminal.EvacuationExitsClear = true;
            PassedCount++;
            Logger.Log("FireSafetyVisitor", $"Термінал '{terminal.Name}': усі {terminal.GatesCount} виходів та евакуаційні шляхи вільні.");
        }

        public void VisitJetBridge(JetBridge jetBridge)
        {
            jetBridge.FireSensorsActive = true;
            PassedCount++;
            Logger.Log("FireSafetyVisitor", $"Телетрап '{jetBridge.Name}': датчики диму та термокабелі справні.");
        }

        public void VisitFuelStorage(FuelStorage fuelStorage)
        {
            fuelStorage.FoamSystemReady = true;
            PassedCount++;
            Logger.Log("FireSafetyVisitor", $"Паливне сховище '{fuelStorage.Name}': система пінного пожежогасіння для {fuelStorage.VolumeTons} т палива готова.");
        }
    }

    public sealed class AviationAuthorityReportVisitor : IAirportVisitor
    {
        public string OperationName => "Звіт для державної авіаслужби";
        private readonly List<string> _reportLines = new List<string>();

        public string GetFullReport() => string.Join(" | ", _reportLines);

        public void VisitRunway(Runway runway)
        {
            string entry = $"[ЗПС {runway.Name}: {runway.LengthMeters}м, пожеж.допуск={(runway.FireHydrantsChecked ? "ТАК" : "НІ")}]";
            _reportLines.Add(entry);
            Logger.Log("AviationReportVisitor", $"Занесено до реєстру: {entry}");
        }

        public void VisitTerminal(Terminal terminal)
        {
            string entry = $"[Термінал {terminal.Name}: {terminal.GatesCount} гейтів, обсл.={terminal.LastMaintenanceCost}грн]";
            _reportLines.Add(entry);
            Logger.Log("AviationReportVisitor", $"Занесено до реєстру: {entry}");
        }

        public void VisitJetBridge(JetBridge jetBridge)
        {
            string entry = $"[Телетрап {jetBridge.Name}: ресурс={jetBridge.OperatingCycles} циклів]";
            _reportLines.Add(entry);
            Logger.Log("AviationReportVisitor", $"Занесено до реєстру: {entry}");
        }

        public void VisitFuelStorage(FuelStorage fuelStorage)
        {
            string entry = $"[Паливо {fuelStorage.Name}: запас={fuelStorage.VolumeTons}т, піна={(fuelStorage.FoamSystemReady ? "ОК" : "НІ")}]";
            _reportLines.Add(entry);
            Logger.Log("AviationReportVisitor", $"Занесено до реєстру: {entry}");
        }
    }

    public class Program
    {
        public static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            RunTask1Scenario();
        }

        public static void RunTask1Scenario()
        {

            var facilities = new List<IAirportFacility>
            {
                new Runway("ЗПС-01L", 3200, 120),
                new Terminal("Термінал A", 15000, 14),
                new JetBridge("Телетрап G-04", 420),
                new FuelStorage("Сховище ПММ №1", 800)
            };

            LogFacilitiesState("Початковий стан інфраструктури (ДО операцій)", facilities);

            var costVisitor = new MaintenanceCostVisitor();
            Logger.Log("AirportDispatcher", $"Запуск операції '{costVisitor.OperationName}'...");
            foreach (var facility in facilities)
            {
                facility.Accept(costVisitor);
            }
            Logger.Log("AirportDispatcher", $"Завершено '{costVisitor.OperationName}'. Загальна вартість: {costVisitor.TotalCost} грн.");
            LogFacilitiesState("Стан інфраструктури ПІСЛЯ розрахунку вартості", facilities);

            var fireVisitor = new FireSafetyInspectionVisitor();
            Logger.Log("AirportDispatcher", $"Запуск операції '{fireVisitor.OperationName}'...");
            foreach (var facility in facilities)
            {
                facility.Accept(fireVisitor);
            }
            Logger.Log("AirportDispatcher", $"Завершено '{fireVisitor.OperationName}'. Перевірено об'єктів: {fireVisitor.PassedCount}.");
            LogFacilitiesState("Стан інфраструктури ПІСЛЯ пожежної перевірки", facilities);

            var reportVisitor = new AviationAuthorityReportVisitor();
            Logger.Log("AirportDispatcher", $"Запуск операції '{reportVisitor.OperationName}'...");
            foreach (var facility in facilities)
            {
                facility.Accept(reportVisitor);
            }
            Logger.Log("AirportDispatcher", $"Підсумковий звіт сформовано: {reportVisitor.GetFullReport()}");

        }

        private static void LogFacilitiesState(string title, IEnumerable<IAirportFacility> facilities)
        {
            Logger.Log("StateSnapshot", $"--- {title} ---");
            foreach (var f in facilities)
            {
                Logger.Log("StateSnapshot", f.GetStateSummary());
            }
        }
    }
}