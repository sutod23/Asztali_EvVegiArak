using Microsoft.VisualStudio.TestTools.UnitTesting;
using EvVegiArakCLI_13A_diak;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvVegiArakCLI_13A_diak.Tests
{
    [TestClass()]
    public class ArakTests
    {
        [TestMethod()]
        [DataRow("10001;Rövidkaraj, kg;2580;2590;2600;2630",9)]
        [DataRow("10001;Rövidkaraj, kg;2580;2590;2600;1630",12)]
        public void MinHonapSorszamTest(string sor, int elvart)
        {
            Arak test = new Arak(sor);
            int aktualis = test.MinHonapSorszam();
            Assert.AreEqual(elvart, aktualis);
        }

        [TestMethod()]
        [DataRow("10001;Rövidkaraj, kg;2580;2590;2600;2630", 10)]
        public void Rosszteszt(string sor, int elvart)
        {
            Arak teszt2 = new Arak(sor);
            int aktualis = teszt2.MinHonapSorszam();
            Assert.AreNotEqual(elvart, aktualis);
        }
    }
}