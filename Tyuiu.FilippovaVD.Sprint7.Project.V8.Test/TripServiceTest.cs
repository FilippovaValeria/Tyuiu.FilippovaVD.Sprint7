using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.FilippovaVD.Sprint7.Project.V8.Lib;

namespace Tyuiu.FilippovaVD.Sprint7.Tests
{
    [TestClass]
    public class TripServiceTests
    {
        private readonly TripService service = new TripService();

        [TestMethod]
        public void TestSearch()
        {
            var trips = new List<Trip>
            {
                new Trip { Destination = "Тюмень" },
                new Trip { Destination = "Омск" }
            };

            var result = service.Search(trips, "Тюмень");

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Тюмень", result[0].Destination);
        }

        [TestMethod]
        public void TestStatistics()
        {
            var trips = new List<Trip>
            {
                new Trip
                {
                    DistanceKm = 100,
                    FuelUsedLitres = 20,
                    CargoMassTons = 2
                },
                new Trip
                {
                    DistanceKm = 200,
                    FuelUsedLitres = 30,
                    CargoMassTons = 3
                }
            };

            var result = service.GetStatistics(trips);

            Assert.AreEqual(300, result.TotalDistance);
            Assert.AreEqual(50, result.TotalFuel);
            Assert.AreEqual(5, result.TotalCargo);
        }

        [TestMethod]
        public void TestFilter()
        {
            var trips = new List<Trip>
            {
                new Trip { TechnicalCondition = "Исправен" },
                new Trip { TechnicalCondition = "Неисправен" }
            };

            var result = service.FilterByCondition(trips, "Исправен");

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Исправен", result[0].TechnicalCondition);
        }
    }
}