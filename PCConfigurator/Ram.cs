namespace PCConfigurator
{
    public class Ram : Component
    {
        public string MemoryType { get; init; }
        public int Capacity { get; init; }
        public decimal Frequency { get; init; }
        public int ModulesCount { get; init; }
        public Ram(string name, decimal price, int powerwatts, string memorytype, int capacity, decimal frequency, int modulescount) : base(name, price, powerwatts) 
        { 
            MemoryType = memorytype;
            Capacity = capacity;
            Frequency = frequency;
            ModulesCount = modulescount;
        }
        public override string GetCharacteristics()
        {
            return $"Тип памяти: {MemoryType}, Объем (ГБ): {Capacity}, Частота: {Frequency}, Количество модулей: {ModulesCount}";
        }
        public override bool IsCompatibleWith(Component other, out string errormessage)
        {
            errormessage = string.Empty;
            if (other is Motherboard motherboard)
            {
                if (MemoryType != motherboard.MemoryTypeRAM)
                {
                    errormessage = $"Тип памяти ОЗУ ({MemoryType}) несовместим с типом памяти слотов для ОЗУ материнской платы ({motherboard.MemoryTypeRAM})";
                    return false;
                }
                if (ModulesCount > motherboard.MemorySlots)
                {
                    errormessage = $"Количество модулей ОЗУ ({ModulesCount}) превышает количество слотов для ОЗУ материнской платы ({motherboard.MemorySlots})";
                    return false;
                }
            }
            return true;
        }
    }
}
