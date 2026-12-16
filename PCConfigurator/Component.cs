namespace PCConfigurator
{
    public abstract class Component : ICompatible, IPriced
    {
        public string Name { get; init; }
        public int PowerWatts { get; init; }
        public decimal Price { get; set; }

        protected Component(string name, decimal price, int powerwatts) // ДЛЯ ПОТРЕБИТЕЛЕЙ
        {
            Name = name;
            PowerWatts = powerwatts;
            Price = price;
            if (powerwatts < 0 || price < 0)
            {
                Console.WriteLine("Ошибка: электропитание или цена не может быть меньше 0");
            }
        }
        protected Component(string name, decimal price) // ДЛЯ БП И КОРПУСА (НЕ ПОТРЕБЛЯЮТ ЭЛЕКТРОЭНЕРГИЮ)
        {
            Name = name;
            Price = price;
            if (price < 0)
            {
                Console.WriteLine("Ошибка: цена не может быть меньше нуля");
            }
        }
        public void UpdatePrice(decimal newprice)
        {
            if (newprice >= 0)
            {
                Price = newprice;
            }
        }
        public virtual bool IsCompatibleWith(Component other, out string errormessage)
        {
            errormessage = string.Empty;
            return true;
        }
        public abstract string GetCharacteristics();
    }
}
