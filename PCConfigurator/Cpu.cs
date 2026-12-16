namespace PCConfigurator
{
    public class Cpu : Component
    {
        public string Socket { get; init; }
        public int Cores { get; init; }
        public int Streams { get; init; }
        public decimal Frequency { get; init; }
        public bool VideoCore { get; init; }
        public Cpu(string name, decimal price, int powerWatts, string socket, int cores, int streams, decimal frequency, bool videocore) : base(name, price, powerWatts)
        {
            Socket = socket;
            Cores = cores;
            Streams = streams;
            Frequency = frequency;
            VideoCore = videocore;
        }
        public override string GetCharacteristics()
        {
            return $"Сокет: {Socket}, Ядра: {Cores}, Потоки: {Streams}, Частота (ГГц): {Frequency}, Наличие интегрированного видеоядра: {VideoCore} Тепловыделение (Вт): {PowerWatts}";
        }
        public override bool IsCompatibleWith(Component other, out string errormessage) // ПЕРЕОПРЕДЕЛЕННЫЙ МЕТОД СОКЕТ CPU = СОКЕТ МАТЕРИНКА
        {
            errormessage = string.Empty;
            if (other is Motherboard motherboard)
            {
                if (Socket != motherboard.Socket)
                {
                    errormessage = $"Сокет процессора ({Socket}) несовместим с сокетом материнской платы ({motherboard.Socket})";
                    return false;
                }
            }
            return true;
        }
    }
}
