namespace PCConfigurator
{
    public class PCBuild
    {
        public string Name { get; set; } = "New build";
        public Motherboard? Motherboard { get; set; }
        public Cpu? Cpu { get; set; }
        public Gpu? Gpu { get; set; }
        public Ram? Ram { get; set; }
        public Powersupply? Powersupply { get; set; }
        public Case? Case {  get; set; }
        public List<Component> GetSelectedComponents()
        {
            var components = new List<Component>();
            if (Motherboard != null) components.Add(Motherboard);
            if (Cpu != null) components.Add(Cpu);
            if (Gpu != null) components.Add(Gpu);
            if (Ram != null) components.Add(Ram);
            if (Powersupply != null) components.Add(Powersupply);
            if (Case != null) components.Add(Case);
            return components;
        }
        public decimal GetTotalPrice()
        {
            decimal total = 0;
            foreach (var item in GetSelectedComponents())
            {
                total += item.Price;
            }
            return total;
        }
        public int GetTotalPowerWatts()
        {
            int total = 0;
            foreach (var item in GetSelectedComponents())
            {
                total += item.PowerWatts;
            }
            return total;
        }
        public List<string> CheckCompatibility()
        {
            var errors = new List<string>();
            foreach (var first in GetSelectedComponents())
            {
                foreach (var second in GetSelectedComponents())
                {
                    if (first == second)
                    {
                        continue;
                    }
                    if (!first.IsCompatibleWith(second, out string error))
                    {
                        errors.Add(error);
                    }
                }
            }
            if (Powersupply != null)
            {
                if (GetTotalPowerWatts() > Powersupply.MaxWatts)
                {
                    string error = "Общее потребление электроэнергии сборки превышает выделяемую электроэнергию блоком питания";
                    errors.Add(error);
                }
            }
            if (Cpu != null && Gpu == null && !Cpu.VideoCore)
            {
                errors.Add("В сборке отсутствует видеокарта, а выбранный процессор не имеет встроенного графического ядра");
            }
            return errors;
        }
    }
}
