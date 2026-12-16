namespace PCConfigurator
{
    public class CatalogData
    {
        public List<Motherboard> Motherboards { get; set; } = new();
        public List<Cpu> Cpus { get; set; } = new();
        public List<Gpu> Gpus { get; set; } = new();
        public List<Ram> Rams { get; set; } = new();
        public List<Powersupply> Powersupplies { get; set; } = new();
        public List<Case> Cases { get; set; } = new();
    }
}
