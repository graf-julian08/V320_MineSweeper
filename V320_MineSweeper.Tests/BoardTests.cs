namespace V320_MineSweeper.Tests
{
    [TestClass]
    public class BoardTests
    {
        [TestMethod]
        public void EinfachesBoardIstAchtFelderBreitUndAchtFelderHoch()
        {
            Board board = new Board();

            board.Initialisiere(new Einfach());

            Assert.AreEqual(8, board.Breite);
            Assert.AreEqual(8, board.Hoehe);
        }

        [TestMethod]
        public void SchweresBoardIstDreissigFelderBreitUndSechzehnFelderHoch()
        {
            Board board = new Board();

            board.Initialisiere(new Schwer());

            Assert.AreEqual(30, board.Breite);
            Assert.AreEqual(16, board.Hoehe);
        }

        [TestMethod]
        [DataRow(8, 8, 10)]
        [DataRow(16, 16, 40)]
        [DataRow(30, 16, 99)]
        [DataRow(3, 3, 1)]
        [DataRow(3, 3, 9)]
        public void BoardHatGenauSoVieleMinenWieVorgegeben(int breite, int hoehe, int minen)
        {
            Board board = new Board();

            board.Initialisiere(new FesteSchwierigkeit(breite, hoehe, minen));

            Assert.AreEqual(minen, ZaehleMinen(board));
        }

        [TestMethod]
        public void NachDemStartIstKeinFeldAufgedeckt()
        {
            Board board = new Board();

            board.Initialisiere(new Einfach());

            for (int y = 0; y < board.Hoehe; y++)
            {
                for (int x = 0; x < board.Breite; x++)
                {
                    Assert.IsFalse(board.GetField(x, y).IstAufgedeckt);
                }
            }
        }

        [TestMethod]
        public void JedesFeldKenntDieAnzahlMinenRundherum()
        {
            Board board = new Board();

            board.Initialisiere(new Mittel());

            for (int y = 0; y < board.Hoehe; y++)
            {
                for (int x = 0; x < board.Breite; x++)
                {
                    if (board.GetField(x, y).IstMine)
                    {
                        continue;
                    }

                    Assert.AreEqual(ZaehleMinenRundherum(board, x, y), board.GetField(x, y).NachbarMinen);
                }
            }
        }

        [TestMethod]
        public void FeldMitMineAufdeckenBeendetDasSpiel()
        {
            Board board = new Board();
            board.Initialisiere(new FesteSchwierigkeit(1, 1, 1));

            bool spielLaeuftWeiter = board.Aufdecken(0, 0);

            Assert.IsFalse(spielLaeuftWeiter);
            Assert.IsTrue(board.GetField(0, 0).IstAufgedeckt);
        }

        [TestMethod]
        public void SicheresFeldAufdeckenLaesstDasSpielWeiterlaufen()
        {
            Board board = new Board();
            board.Initialisiere(new FesteSchwierigkeit(2, 1, 1));
            int sicheresX = board.GetField(0, 0).IstMine ? 1 : 0;

            bool spielLaeuftWeiter = board.Aufdecken(sicheresX, 0);

            Assert.IsTrue(spielLaeuftWeiter);
            Assert.IsTrue(board.GetField(sicheresX, 0).IstAufgedeckt);
        }

        [TestMethod]
        public void FeldNebenEinerMineDecktNurSichSelbstAuf()
        {
            Board board = new Board();
            board.Initialisiere(new FesteSchwierigkeit(2, 1, 1));
            int sicheresX = board.GetField(0, 0).IstMine ? 1 : 0;
            int minenX = 1 - sicheresX;

            board.Aufdecken(sicheresX, 0);

            Assert.AreEqual(1, board.GetField(sicheresX, 0).NachbarMinen);
            Assert.IsFalse(board.GetField(minenX, 0).IstAufgedeckt);
        }

        [TestMethod]
        public void LeeresFeldDecktAlleNachbarfelderAuf()
        {
            Board board = new Board();
            board.Initialisiere(new FesteSchwierigkeit(3, 3, 0));

            board.Aufdecken(1, 1);

            for (int y = 0; y < 3; y++)
            {
                for (int x = 0; x < 3; x++)
                {
                    Assert.IsTrue(board.GetField(x, y).IstAufgedeckt);
                }
            }
        }

        [TestMethod]
        public void LeeresFeldInDerEckeDecktDasGanzeBoardAuf()
        {
            Board board = new Board();
            board.Initialisiere(new FesteSchwierigkeit(5, 4, 0));

            board.Aufdecken(0, 0);

            Assert.IsTrue(board.GetField(4, 3).IstAufgedeckt);
            Assert.IsTrue(board.IstGewonnen());
        }

        [TestMethod]
        [DataRow(-1, 0)]
        [DataRow(0, -1)]
        [DataRow(8, 0)]
        [DataRow(0, 8)]
        public void KoordinateAusserhalbDesBoardsFuehrtNichtZumAbsturz(int x, int y)
        {
            Board board = new Board();
            board.Initialisiere(new Einfach());

            bool spielLaeuftWeiter = board.Aufdecken(x, y);

            Assert.IsTrue(spielLaeuftWeiter);
        }

        [TestMethod]
        public void BereitsAufgedecktesFeldNochmalsAufdeckenAendertNichts()
        {
            Board board = new Board();
            board.Initialisiere(new FesteSchwierigkeit(2, 1, 1));
            int sicheresX = board.GetField(0, 0).IstMine ? 1 : 0;
            int minenX = 1 - sicheresX;
            board.Aufdecken(sicheresX, 0);

            bool spielLaeuftWeiter = board.Aufdecken(sicheresX, 0);

            Assert.IsTrue(spielLaeuftWeiter);
            Assert.IsTrue(board.GetField(sicheresX, 0).IstAufgedeckt);
            Assert.IsFalse(board.GetField(minenX, 0).IstAufgedeckt);
        }

        [TestMethod]
        public void SpielIstNichtGewonnenSolangeSichereFelderVerdecktSind()
        {
            Board board = new Board();

            board.Initialisiere(new FesteSchwierigkeit(2, 1, 1));

            Assert.IsFalse(board.IstGewonnen());
        }

        [TestMethod]
        public void SpielIstGewonnenWennAlleSicherenFelderAufgedecktSind()
        {
            Board board = new Board();
            board.Initialisiere(new FesteSchwierigkeit(2, 1, 1));
            int sicheresX = board.GetField(0, 0).IstMine ? 1 : 0;

            board.Aufdecken(sicheresX, 0);

            Assert.IsTrue(board.IstGewonnen());
        }

        [TestMethod]
        public void WiederhergestelltesBoardIstWieVorDemZug()
        {
            Board board = new Board();
            board.Initialisiere(new FesteSchwierigkeit(3, 3, 0));
            Memento vorDemZug = board.ErstelleMemento();
            board.Aufdecken(1, 1);

            board.StelleWiederher(vorDemZug);

            Assert.IsFalse(board.GetField(1, 1).IstAufgedeckt);
            Assert.IsFalse(board.IstGewonnen());
        }

        [TestMethod]
        public void GespeicherterZustandBleibtGleichWennWeitergespieltWird()
        {
            Board board = new Board();
            board.Initialisiere(new FesteSchwierigkeit(3, 3, 0));
            Memento vorDemZug = board.ErstelleMemento();

            board.Aufdecken(1, 1);

            Assert.IsFalse(vorDemZug.Zustand[1, 1].IstAufgedeckt);
        }

        private static int ZaehleMinen(Board board)
        {
            int minen = 0;
            for (int y = 0; y < board.Hoehe; y++)
            {
                for (int x = 0; x < board.Breite; x++)
                {
                    if (board.GetField(x, y).IstMine)
                    {
                        minen++;
                    }
                }
            }
            return minen;
        }

        private static int ZaehleMinenRundherum(Board board, int x, int y)
        {
            int minen = 0;
            for (int nachbarY = y - 1; nachbarY <= y + 1; nachbarY++)
            {
                for (int nachbarX = x - 1; nachbarX <= x + 1; nachbarX++)
                {
                    bool imBoard = nachbarX >= 0 && nachbarX < board.Breite && nachbarY >= 0 && nachbarY < board.Hoehe;
                    if (imBoard && board.GetField(nachbarX, nachbarY).IstMine)
                    {
                        minen++;
                    }
                }
            }
            return minen;
        }
    }
}
