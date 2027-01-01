namespace GasStation.Core.DistributionLaws
{
    public class DeterminedDistribution : IDistributionLaw
    {
        private readonly double constNumber;

        public DeterminedDistribution(double constNumber)
        {
            this.constNumber = constNumber;
        }

        public double ConstNumber
        {
            get { return constNumber; }
        }

        public double GetRandNumber()
        {
            return constNumber;
        }
    }
}
