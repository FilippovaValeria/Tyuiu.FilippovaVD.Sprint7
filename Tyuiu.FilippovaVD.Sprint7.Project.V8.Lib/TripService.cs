using System;
using System.Collections.Generic;
using System.Linq;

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
}