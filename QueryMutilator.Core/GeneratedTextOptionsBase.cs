namespace QueryMutilator.Core
{
    public abstract class GeneratedTextOptionsBase
    {
        public GeneratedTextOptionsBase(int odds)
        {
            this.Probability = 1 / (double)odds;
        }

        public GeneratedTextOptionsBase(double percentage)
        {
            this.Probability = percentage;
        }

        public double Probability { get; set; }
    }
}
