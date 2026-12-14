namespace V320_MineSweeper.Tests
{
    public class FesteSchwierigkeit : ISchwierigkeit
    {
        private readonly int _breite;
        private readonly int _hoehe;
        private readonly int _minen;

        public FesteSchwierigkeit(int breite, int hoehe, int minen)
        {
            _breite = breite;
            _hoehe = hoehe;
            _minen = minen;
        }

        public int LiefereBreite() => _breite;
        public int LiefereHoehe() => _hoehe;
        public int LiefereMinenAnzahl() => _minen;
    }
}
