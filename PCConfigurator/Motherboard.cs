namespace PCConfigurator
{
    public class Motherboard : Component
    {
        public string Socket { get; init; }
        public int MemorySlots { get; init; }
        public string MemoryTypeRAM { get; init; }
        public string FormFactor { get; init; }
        public Motherboard(string name, decimal price, int powerwatts, string socket, int memoryslots, string memorytyperam, string formfactor) : base(name, price, powerwatts)
        {
            Socket = socket;
            MemorySlots = memoryslots;
            MemoryTypeRAM = memorytyperam;
            FormFactor = formfactor;
        }
        public override string GetCharacteristics()
        {
            return $"Сокет: {Socket}, Количество слотов для оперативной памяти: {MemorySlots}, Тип памяти слотов оперативной памяти: {MemoryTypeRAM}, Форм-фактор: {FormFactor}";
        }
    }
}
