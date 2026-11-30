using FeedCalculator;

namespace UnitTests
{
    public class UnitTest1
    {
        [Fact]
        public void Calculate_WhenAllFieldsAreNull_ReturnsZero()
        {
            // Arrange (падрыхтоўка)
            var calculator = new FeedCalculatorModel();

            // Act (дзеянне)
            double result = calculator.Calculate();

            // Assert (праверка)
            Assert.Equal(0.0, result);
        }

        [Theory]
        [InlineData(1, 14.8)] // 0.017 * 400 + 8 = 14.8
        [InlineData(5, 74.0)] // 14.8 * 5 = 74.0
        public void Calculate_Calves0To8_CalculatesCorrectly(int count, double expected)
        {
            var calculator = new FeedCalculatorModel { Calves0To8 = count };

            double result = calculator.Calculate();

            Assert.Equal(expected, result);
        }

        [Fact]
        public void Calculate_Calves9To15_CalculatesCorrectly()
        {
            var calculator = new FeedCalculatorModel { Calves9To15 = 3 };

            double result = calculator.Calculate();

            Assert.Equal(30.0, result); // 10 * 3
        }

        [Fact]
        public void Calculate_DryAndMaleCows_CalculatesCorrectly()
        {
            var calculator = new FeedCalculatorModel
            {
                DryCows = 2,
                MaleCows = 3
            };

            double result = calculator.Calculate();

            // 0.017 * 400 * (2 + 3) = 6.8 * 5 = 34.0
            Assert.Equal(34.0, result);
        }

        [Fact]
        public void Calculate_PregnantCows_CalculatesCorrectly()
        {
            var calculator = new FeedCalculatorModel { PregnantCows = 4 };

            double result = calculator.Calculate();

            // (0.017 * 400 + 0.5) * 4 = 7.3 * 4 = 29.2
            Assert.Equal(29.2, result);
        }

        [Fact]
        public void Calculate_FullHerdForMultipleDays_CalculatesAndRoundsCorrectly()
        {
            var calculator = new FeedCalculatorModel
            {
                Calves0To8 = 2,   // 29.6
                Calves9To15 = 1,  // 10.0
                DryCows = 3,      // 20.4
                PregnantCows = 2, // 14.6
                MaleCows = 1,     // 6.8
                Days = 7          // Сума за дзень: 81.4 * 7 = 569.8
            };

            double result = calculator.Calculate();

            Assert.Equal(569.8, result);
            Assert.Equal(569.8, calculator.Overall);
        }

        [Fact]
        public void Reset_ClearsAllPropertiesToNull()
        {
            var calculator = new FeedCalculatorModel
            {
                Calves0To8 = 5,
                Calves9To15 = 4,
                DryCows = 3,
                PregnantCows = 2,
                MaleCows = 1,
                Days = 10
            };

            calculator.Reset();

            Assert.Null(calculator.Calves0To8);
            Assert.Null(calculator.Calves9To15);
            Assert.Null(calculator.DryCows);
            Assert.Null(calculator.PregnantCows);
            Assert.Null(calculator.MaleCows);
            Assert.Null(calculator.Days);
        }
    }
}

