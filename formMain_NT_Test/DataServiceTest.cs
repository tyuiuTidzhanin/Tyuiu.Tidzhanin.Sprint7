using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Data;
using formMain_NT_Lib;

namespace formMain_NT_Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void LoadTripsFromCsv_ReturnsData()
        {
            DataService_NT service = new DataService_NT();
            string path = @"C:\tidzhanin\Tyuiu.Tidzhanin.Sprint7\Trips.csv";

            DataTable table = service.LoadTripsFromCsv_NT(path);

            Assert.IsNotNull(table);
            Assert.IsTrue(table.Rows.Count > 0);
            Assert.AreEqual(19, table.Columns.Count);
        }
    }
}
