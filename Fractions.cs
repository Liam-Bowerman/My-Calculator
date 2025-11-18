 namespace Fractions
 {
    public class Fraction
    {
        private string equationType;
        private int numOfFractions;
        public Fraction(string equationType, int numOfFractions)
        {
            this.equationType = equationType;
            this.numOfFractions = numOfFractions;
        }
        public void addFractions()
        {
            int numerator1 = int.Parse(Console.ReadLine());
            Console.Write("/");
            int denominator1 = int.Parse(Console.ReadLine());
        }
    }
}
