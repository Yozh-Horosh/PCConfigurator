namespace PCConfigurator
{
    public interface IPriced
    {
        public decimal Price { get; }
        void UpdatePrice(decimal newprice);
    }
}
