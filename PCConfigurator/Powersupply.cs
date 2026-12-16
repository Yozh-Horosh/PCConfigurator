namespace PCConfigurator
{
    public class Powersupply : Component
    {
        public int MaxWatts { get; init; }

        public Powersupply(string name, decimal price, int maxwatts) : base(name, price)
        {
            MaxWatts = maxwatts;
        }

        public override string GetCharacteristics()
        {
            return $"Мощность (Вт): {MaxWatts}";
        }
    }
}
