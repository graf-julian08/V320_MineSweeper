namespace V320_MineSweeper.Tests
{
    [TestClass]
    public class FeldTests
    {
        [TestMethod]
        public void NeuesFeldIstVerdecktUndOhneMine()
        {
            Feld feld = new Feld();

            Assert.IsFalse(feld.IstAufgedeckt);
            Assert.IsFalse(feld.IstMine);
            Assert.AreEqual(0, feld.NachbarMinen);
        }

        [TestMethod]
        public void KopieHatDieGleichenWerteWieDasOriginal()
        {
            Feld original = new Feld { IstMine = false, IstAufgedeckt = true, NachbarMinen = 3 };

            Feld kopie = original.Clone();

            Assert.AreNotSame(original, kopie);
            Assert.AreEqual(original.IstMine, kopie.IstMine);
            Assert.AreEqual(original.IstAufgedeckt, kopie.IstAufgedeckt);
            Assert.AreEqual(original.NachbarMinen, kopie.NachbarMinen);
        }

        [TestMethod]
        public void AenderungAnDerKopieVeraendertDasOriginalNicht()
        {
            Feld original = new Feld();
            Feld kopie = original.Clone();

            kopie.IstAufgedeckt = true;

            Assert.IsFalse(original.IstAufgedeckt);
        }
    }
}
