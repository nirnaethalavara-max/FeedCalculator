namespace FeedCalculator
{
    public class FeedCalculatorModel
    {
        public const double CowWeight = 400.0;

        // Каэфіцыенты і нормы кармавых адзінак на 1 галаву ў суткі
        private const double BaseMaintenanceFactor = 0.017; // Базавы каэфіцыент на 1 кг жывой масы
        private const double Calves0To8ExtraUnits = 8.0;    // Дадаткова для цялят 0–8 мес.
        private const double Calves9To15DailyUnits = 10.0;  // Фіксаваная норма для цялят 9–15 мес.
        private const double PregnantExtraUnits = 0.5;      // Дадаткова на сцельнасць (7–9 мес.)

        public int? Calves0To8 { get; set; }
        public int? Calves9To15 { get; set; }
        public int? DryCows { get; set; }
        public int? PregnantCows { get; set; }
        public int? MaleCows { get; set; }
        public int? Days { get; set; }
        public double Overall { get; set; }

        public double Calculate()
        {
            double baseCowNorm = BaseMaintenanceFactor * CowWeight;

            double dailyTotal =
                (baseCowNorm + Calves0To8ExtraUnits) * (Calves0To8 ?? 0) +
                Calves9To15DailyUnits * (Calves9To15 ?? 0) +
                baseCowNorm * ((DryCows ?? 0) + (MaleCows ?? 0)) +
                (baseCowNorm + PregnantExtraUnits) * (PregnantCows ?? 0);

            Overall = Math.Round(dailyTotal * (Days ?? 1), 1, MidpointRounding.AwayFromZero);
            return Overall;
        }

        public void Reset()
        {
            Calves0To8 = null;
            Calves9To15 = null;
            DryCows = null;
            PregnantCows = null;
            MaleCows = null;
            Days = null;
        }
    }
}
