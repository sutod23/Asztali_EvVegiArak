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
    public class ProgramTests
    {
        [TestMethod()]
        [DataRow(12, 10, 20, 30, 10)]
        public void MinSorszamTest(int szept, int okt, int nov, int dec, int elvárt)
        {
            int aktualis = Program.MinSorszam(szept, okt, nov, dec);
            Assert.AreEqual(elvárt,aktualis);
        }
    }
}