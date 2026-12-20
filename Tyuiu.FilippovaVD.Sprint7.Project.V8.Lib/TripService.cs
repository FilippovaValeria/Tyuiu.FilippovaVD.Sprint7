using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using static System.Formats.Asn1.AsnWriter;

namespace Tyuiu.FilippovaVD.Sprint7.Project.V8.Lib
{
    public class Trip
    {
        public string CarNumber { get; set; } = "";
        public string CarBrand { get; set; } = "";
        public string TechnicalCondition { get; set; } = "Исправен";
        public string CarLocation { get; set; } = "";
        public decimal AverageSpeed { get; set; }
        public decimal LoadCapacity { get; set; }
        public decimal FuelConsumptionPer100Km { get; set; }

        public string DriverPersonnelNumber { get; set; } = "";
        public string DriverFullName { get; set; } = "";
        public DateTime DriverBirthDate { get; set; } = new(1990, 1, 1);
        public int DriverExperienceYears { get; set; }
        public decimal DriverSalary { get; set; }

        public DateTime DepartureDate { get; set; } = DateTime.Today;
        public DateTime ArrivalDate { get; set; } = DateTime.Today;
        public string Destination { get; set; } = "";
        public decimal DistanceKm { get; set; }
        public decimal FuelUsedLitres { get; set; }
        public decimal CargoMassTons { get; set; }
    }

    public class TripService
    {
        public List<Trip> Search(IEnumerable<Trip> trips, string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return trips.ToList();
            query = query.Trim();
            return trips.Where(t =>
                t.CarNumber.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                t.CarBrand.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                t.DriverFullName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                t.Destination.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                t.DriverPersonnelNumber.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public List<Trip> FilterByCondition(IEnumerable<Trip> trips, string condition)
        {
            return condition == "Все состояния"
                ? trips.ToList()
                : trips.Where(t => t.TechnicalCondition == condition).ToList();
        }

        public TripStatistics GetStatistics(IEnumerable<Trip> trips)
        {
            var list = trips.ToList();
            if (list.Count == 0) return new TripStatistics();
            return new TripStatistics
            {
                Count = list.Count,
                TotalDistance = list.Sum(t => t.DistanceKm),
                AverageDistance = list.Average(t => t.DistanceKm),
                MinDistance = list.Min(t => t.DistanceKm),
                MaxDistance = list.Max(t => t.DistanceKm),
                TotalFuel = list.Sum(t => t.FuelUsedLitres),
                TotalCargo = list.Sum(t => t.CargoMassTons)
            };
        }
    }

    public class TripStatistics
    {
        public int Count { get; set; }
        public decimal TotalDistance { get; set; }
        public decimal AverageDistance { get; set; }
        public decimal MinDistance { get; set; }
        public decimal MaxDistance { get; set; }
        public decimal TotalFuel { get; set; }
        public decimal TotalCargo { get; set; }
    }
    public class CsvTripRepository
    {
        public void Save(string filePath, IEnumerable<Trip> trips)
        {
            var lines = new List<string>();

            lines.Add(string.Join(";", new[]
            {
                "CarNumber",
                "CarBrand",
                "TechnicalCondition",
                "CarLocation",
                "AverageSpeed",
                "LoadCapacity",
                "FuelConsumptionPer100Km",
                "DriverPersonnelNumber",
                "DriverFullName",
                "DriverBirthDate",
                "DriverExperienceYears",
                "DriverSalary",
                "DepartureDate",
                "ArrivalDate",
                "Destination",
                "DistanceKm",
                "FuelUsedLitres",
                "CargoMassTons"
            }));

            foreach (var t in trips)
            {
                string[] values =
                {
                    t.CarNumber,
                    t.CarBrand,
                    t.TechnicalCondition,
                    t.CarLocation,
                    t.AverageSpeed.ToString(CultureInfo.InvariantCulture),
                    t.LoadCapacity.ToString(CultureInfo.InvariantCulture),
                    t.FuelConsumptionPer100Km.ToString(CultureInfo.InvariantCulture),
                    t.DriverPersonnelNumber,
                    t.DriverFullName,
                    t.DriverBirthDate.ToString("yyyy-MM-dd"),
                    t.DriverExperienceYears.ToString(),
                    t.DriverSalary.ToString(CultureInfo.InvariantCulture),
                    t.DepartureDate.ToString("yyyy-MM-dd"),
                    t.ArrivalDate.ToString("yyyy-MM-dd"),
                    t.Destination,
                    t.DistanceKm.ToString(CultureInfo.InvariantCulture),
                    t.FuelUsedLitres.ToString(CultureInfo.InvariantCulture),
                    t.CargoMassTons.ToString(CultureInfo.InvariantCulture)
                };

                    lines.Add(string.Join(";", values.Select(Escape)));
                }

                File.WriteAllLines(filePath, lines, Encoding.UTF8);
            }

        public List<Trip> Load(string filePath)
        {
            var trips = new List<Trip>();

            if (!File.Exists(filePath))
                throw new FileNotFoundException("CSV-файл не найден.", filePath);

            var lines = File.ReadAllLines(filePath, Encoding.UTF8);

            foreach (var line in lines.Skip(1))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                var values = ParseLine(line);

                if (values.Count != 18)
                    throw new FormatException("В строке CSV обнаружено неверное количество столбцов.");

                var trip = new Trip
                {
                    CarNumber = values[0],
                    CarBrand = values[1],
                    TechnicalCondition = values[2],
                    CarLocation = values[3],

                    AverageSpeed = decimal.Parse(values[4], CultureInfo.InvariantCulture),
                    LoadCapacity = decimal.Parse(values[5], CultureInfo.InvariantCulture),
                    FuelConsumptionPer100Km = decimal.Parse(values[6], CultureInfo.InvariantCulture),

                    DriverPersonnelNumber = values[7],
                    DriverFullName = values[8],
                    DriverBirthDate = DateTime.ParseExact(
                        values[9], "yyyy-MM-dd", CultureInfo.InvariantCulture),

                    DriverExperienceYears = int.Parse(values[10]),
                    DriverSalary = decimal.Parse(values[11], CultureInfo.InvariantCulture),

                    DepartureDate = DateTime.ParseExact(
                        values[12], "yyyy-MM-dd", CultureInfo.InvariantCulture),

                    ArrivalDate = DateTime.ParseExact(
                        values[13], "yyyy-MM-dd", CultureInfo.InvariantCulture),

                    Destination = values[14],
                    DistanceKm = decimal.Parse(values[15], CultureInfo.InvariantCulture),
                    FuelUsedLitres = decimal.Parse(values[16], CultureInfo.InvariantCulture),
                    CargoMassTons = decimal.Parse(values[17], CultureInfo.InvariantCulture)
                };

                trips.Add(trip);
            }

            return trips;
        }

        private string Escape(string value)
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        private List<string> ParseLine(string line)
        {
            var result = new List<string>();
            var current = new StringBuilder();
            bool insideQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    if (insideQuotes &&
                        i + 1 < line.Length &&
                        line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        insideQuotes = !insideQuotes;
                    }
                }
                else if (c == ';' && !insideQuotes)
                {
                    result.Add(current.ToString());
                    current.Clear();
                }
                else
                {
                    current.Append(c);
                }
            }

            result.Add(current.ToString());

            return result;
        }
    }
}
                