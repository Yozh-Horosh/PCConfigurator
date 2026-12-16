namespace PCConfigurator
{
    public class Gpu : Component
    {
        public int VRam {  get; init; }
        public string MemoryType { get; init; }
        public Gpu(string name, decimal price, int powerWatts, int vram, string memorytype) : base(name, price, powerWatts)
        {
            VRam = vram;
            MemoryType = memorytype;
        }
        public override string GetCharacteristics()
        {
            return $"Объем видеопамяти (ГБ): {VRam}, Тип памяти: {MemoryType}";
        }
    }
}
