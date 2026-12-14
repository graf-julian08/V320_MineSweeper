namespace V320_MineSweeper.Tests
{
    [TestClass]
    public class CaretakerTests
    {
        [TestMethod]
        public void NeuerCaretakerHatKeineHistorie()
        {
            Caretaker caretaker = new Caretaker();

            Assert.IsFalse(caretaker.HatHistorie);
        }

        [TestMethod]
        public void OhneHistorieGibtEsKeinenLetztenZustand()
        {
            Caretaker caretaker = new Caretaker();

            Memento letzterZustand = caretaker.LiefereLetztenZustand();

            Assert.IsNull(letzterZustand);
        }

        [TestMethod]
        public void NachDemSpeichernHatDerCaretakerEineHistorie()
        {
            Caretaker caretaker = new Caretaker();

            caretaker.Save(ErstelleZustand());

            Assert.IsTrue(caretaker.HatHistorie);
        }

        [TestMethod]
        public void ZuletztGespeicherterZustandKommtZuerstZurueck()
        {
            Caretaker caretaker = new Caretaker();
            Memento ersterZug = ErstelleZustand();
            Memento zweiterZug = ErstelleZustand();
            caretaker.Save(ersterZug);
            caretaker.Save(zweiterZug);

            Memento letzterZustand = caretaker.LiefereLetztenZustand();

            Assert.AreSame(zweiterZug, letzterZustand);
        }

        [TestMethod]
        public void NachAllenUndosIstDieHistorieLeer()
        {
            Caretaker caretaker = new Caretaker();
            caretaker.Save(ErstelleZustand());
            caretaker.Save(ErstelleZustand());

            caretaker.LiefereLetztenZustand();
            caretaker.LiefereLetztenZustand();

            Assert.IsFalse(caretaker.HatHistorie);
            Assert.IsNull(caretaker.LiefereLetztenZustand());
        }

        private static Memento ErstelleZustand()
        {
            Board board = new Board();
            board.Initialisiere(new FesteSchwierigkeit(2, 2, 1));
            return board.ErstelleMemento();
        }
    }
}
