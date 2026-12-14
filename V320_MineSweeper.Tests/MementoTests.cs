namespace V320_MineSweeper.Tests
{
    [TestClass]
    public class MementoTests
    {
        [TestMethod]
        public void MementoMerktSichDieGroesseDesBoards()
        {
            Board board = new Board();
            board.Initialisiere(new FesteSchwierigkeit(5, 3, 2));

            Memento memento = board.ErstelleMemento();

            Assert.AreEqual(5, memento.Breite);
            Assert.AreEqual(3, memento.Hoehe);
        }

        [TestMethod]
        public void MementoSpeichertKopienUndNichtDieOriginalFelder()
        {
            Board board = new Board();
            board.Initialisiere(new FesteSchwierigkeit(2, 2, 1));

            Memento memento = board.ErstelleMemento();

            Assert.AreNotSame(board.GetField(0, 0), memento.Zustand[0, 0]);
            Assert.AreEqual(board.GetField(0, 0).IstMine, memento.Zustand[0, 0].IstMine);
        }
    }
}
