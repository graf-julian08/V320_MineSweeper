namespace V320_MineSweeper.Tests
{
    [TestClass]
    public class SchwierigkeitTests
    {
        [TestMethod]
        public void EinfachHatAchtMalAchtFelderUndZehnMinen()
        {
            ISchwierigkeit einfach = new Einfach();

            Assert.AreEqual(8, einfach.LiefereBreite());
            Assert.AreEqual(8, einfach.LiefereHoehe());
            Assert.AreEqual(10, einfach.LiefereMinenAnzahl());
        }

        [TestMethod]
        public void MittelHatSechzehnMalSechzehnFelderUndVierzigMinen()
        {
            ISchwierigkeit mittel = new Mittel();

            Assert.AreEqual(16, mittel.LiefereBreite());
            Assert.AreEqual(16, mittel.LiefereHoehe());
            Assert.AreEqual(40, mittel.LiefereMinenAnzahl());
        }

        [TestMethod]
        public void SchwerHatDreissigMalSechzehnFelderUndNeunundneunzigMinen()
        {
            ISchwierigkeit schwer = new Schwer();

            Assert.AreEqual(30, schwer.LiefereBreite());
            Assert.AreEqual(16, schwer.LiefereHoehe());
            Assert.AreEqual(99, schwer.LiefereMinenAnzahl());
        }
    }
}
