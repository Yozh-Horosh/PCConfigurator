using System.Text.Encodings.Web;
using System.Text.Json;

namespace PCConfigurator
{
    public class StorageService
    {
        public void SaveComponents(CatalogData data)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            };
            string json = JsonSerializer.Serialize(data, options);
            File.WriteAllText("catalog.json", json);
        }
        public CatalogData LoadComponents()
        {
            if (!File.Exists("catalog.json"))
            {
                var catalogdata = new CatalogData();
                // МАТЕРИНКИ
                //LGA1200
                catalogdata.Motherboards.Add(new Motherboard("ASUS PRIME H510M-K", 6599m, 35, "LGA1200", 2, "DDR4", "Micro-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("MSI H510M-A PRO", 6999m, 35, "LGA1200", 2, "DDR4", "Micro-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("GIGABYTE B560M DS3H V2", 8999m, 40, "LGA1200", 4, "DDR4", "Micro-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("MSI MAG B560M MORTAR WIFI", 11499m, 45, "LGA1200", 4, "DDR4", "Micro-ATX"));
                // LGA1700
                catalogdata.Motherboards.Add(new Motherboard("MSI B760 GAMING PLUS WIFI", 16199m, 50, "LGA1700", 4, "DDR4", "Standart-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("GIGABYTE H610M H V2 DDR4", 7199m, 35, "LGA1700", 2, "DDR4", "Micro-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("MSI PRO H610M-E DDR4", 7499m, 35, "LGA1700", 2, "DDR4", "Micro-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("ASRock B660M Pro RS", 10499m, 45, "LGA1700", 4, "DDR4", "Micro-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("GIGABYTE B760M DS3H DDR4", 11999m, 45, "LGA1700", 4, "DDR4", "Micro-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("MSI PRO B760M-A WIFI DDR4", 13999m, 50, "LGA1700", 4, "DDR4", "Micro-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("ASUS PRIME B760M-A WIFI", 14599m, 50, "LGA1700", 4, "DDR5", "Micro-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("GIGABYTE B760 AORUS ELITE AX", 19499m, 55, "LGA1700", 4, "DDR5", "Standart-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("MSI MAG B760 TOMAHAWK WIFI", 21499m, 60, "LGA1700", 4, "DDR5", "Standart-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("MSI PRO Z790-P WIFI", 22999m, 65, "LGA1700", 4, "DDR5", "Standart-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("ASUS ROG STRIX B760-I GAMING WIFI", 23499m, 50, "LGA1700", 2, "DDR5", "Mini-ITX"));
                catalogdata.Motherboards.Add(new Motherboard("ASUS ROG STRIX Z790-F GAMING WIFI", 38999m, 75, "LGA1700", 4, "DDR5", "Standart-ATX"));
                // LGA1851
                catalogdata.Motherboards.Add(new Motherboard("ASUS PRIME B860M-A WIFI", 18999m, 50, "LGA1851", 4, "DDR5", "Micro-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("GIGABYTE B860M GAMING X WIFI6E", 20499m, 55, "LGA1851", 4, "DDR5", "Micro-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("MSI MAG B860 TOMAHAWK WIFI", 24999m, 60, "LGA1851", 4, "DDR5", "Standart-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("MSI PRO Z890-P WIFI", 26999m, 65, "LGA1851", 4, "DDR5", "Standart-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("GIGABYTE Z890 AORUS ELITE WIFI7", 33499m, 70, "LGA1851", 4, "DDR5", "Standart-ATX"));
                // AM4
                catalogdata.Motherboards.Add(new Motherboard("ASRock A320M-HDV R4.0", 4999m, 30, "AM4", 2, "DDR4", "Micro-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("ASRock B450M-HDV R4.0", 5999m, 35, "AM4", 2, "DDR4", "Micro-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("GIGABYTE A520M K V2", 6299m, 35, "AM4", 2, "DDR4", "Micro-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("ASUS PRIME A520M-K", 6499m, 35, "AM4", 2, "DDR4", "Micro-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("MSI A520M-A PRO", 6599m, 35, "AM4", 2, "DDR4", "Micro-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("GIGABYTE B450M DS3H V2", 7999m, 40, "AM4", 4, "DDR4", "Micro-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("ASUS PRIME B450M-A II", 8499m, 40, "AM4", 4, "DDR4", "Micro-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("MSI B450M PRO-VDH MAX", 8699m, 40, "AM4", 4, "DDR4", "Micro-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("GIGABYTE B550M K", 9299m, 40, "AM4", 4, "DDR4", "Micro-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("GIGABYTE B550M AORUS ELITE", 10999m, 45, "AM4", 4, "DDR4", "Micro-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("ASRock B550 Phantom Gaming 4", 11299m, 45, "AM4", 4, "DDR4", "Standart-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("MSI B550M PRO-VDH WIFI", 11499m, 45, "AM4", 4, "DDR4", "Micro-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("MSI MPG B550 GAMING PLUS", 13899m, 50, "AM4", 4, "DDR4", "Standart-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("GIGABYTE B550 AORUS ELITE V2", 14499m, 50, "AM4", 4, "DDR4", "Standart-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("ASUS TUF GAMING B550-PLUS", 14999m, 50, "AM4", 4, "DDR4", "Standart-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("GIGABYTE B550I AORUS PRO AX", 18499m, 45, "AM4", 2, "DDR4", "Mini-ITX"));
                catalogdata.Motherboards.Add(new Motherboard("ASUS ROG STRIX B550-F GAMING WIFI II", 19999m, 55, "AM4", 4, "DDR4", "Standart-ATX"));
                // AM5
                catalogdata.Motherboards.Add(new Motherboard("GIGABYTE A620M H", 9499m, 40, "AM5", 2, "DDR5", "Micro-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("ASUS PRIME A620M-K", 9999m, 40, "AM5", 2, "DDR5", "Micro-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("ASUS PRIME B650M-K", 11999m, 45, "AM5", 2, "DDR5", "Micro-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("ASRock B650M-HDV/M.2", 12999m, 45, "AM5", 2, "DDR5", "Micro-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("MSI PRO B650M-P", 13499m, 45, "AM5", 4, "DDR5", "Micro-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("GIGABYTE B650M GAMING X AX", 16499m, 50, "AM5", 4, "DDR5", "Micro-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("GIGABYTE B650 EAGLE AX", 18999m, 55, "AM5", 4, "DDR5", "Standart-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("ASUS TUF GAMING B650-PLUS WIFI", 21999m, 60, "AM5", 4, "DDR5", "Standart-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("MSI MAG B650 TOMAHAWK WIFI", 23999m, 60, "AM5", 4, "DDR5", "Standart-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("ASRock B650E PG RIPTIDE WIFI", 24499m, 60, "AM5", 4, "DDR5", "Standart-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("MSI MPG B650I EDGE WIFI", 25999m, 50, "AM5", 2, "DDR5", "Mini-ITX"));
                catalogdata.Motherboards.Add(new Motherboard("MSI MAG X670E TOMAHAWK WIFI", 32999m, 70, "AM5", 4, "DDR5", "Standart-ATX"));
                catalogdata.Motherboards.Add(new Motherboard("ASUS ROG STRIX X670E-A GAMING WIFI", 39999m, 75, "AM5", 4, "DDR5", "Standart-ATX"));
                // ПРОЦЕССОРЫ
                // LGA1200
                catalogdata.Cpus.Add(new Cpu("Intel Core i3-10100F OEM", 6499m, 65, "LGA1200", 4, 8, 3.6m, false));
                catalogdata.Cpus.Add(new Cpu("Intel Core i3-10105F OEM", 6999m, 65, "LGA1200", 4, 8, 3.7m, false));
                catalogdata.Cpus.Add(new Cpu("Intel Core i5-10400F OEM", 9999m, 65, "LGA1200", 6, 12, 2.9m, false));
                catalogdata.Cpus.Add(new Cpu("Intel Core i5-11400F OEM", 11499m, 65, "LGA1200", 6, 12, 2.6m, false));
                catalogdata.Cpus.Add(new Cpu("Intel Core i7-10700F OEM", 18999m, 65, "LGA1200", 8, 16, 2.9m, false));
                catalogdata.Cpus.Add(new Cpu("Intel Core i7-11700F OEM", 20999m, 65, "LGA1200", 8, 16, 2.5m, false));
                // LGA1700
                catalogdata.Cpus.Add(new Cpu("Intel Core i5-13400 OEM", 16299m, 148, "LGA1700", 10, 16, 2.5m, true));
                catalogdata.Cpus.Add(new Cpu("Intel Core i3-12100F OEM", 8499m, 58, "LGA1700", 4, 8, 3.3m, false));
                catalogdata.Cpus.Add(new Cpu("Intel Core i3-13100F OEM", 9999m, 58, "LGA1700", 4, 8, 3.4m, false));
                catalogdata.Cpus.Add(new Cpu("Intel Core i3-14100F OEM", 10999m, 58, "LGA1700", 4, 8, 3.5m, false));
                catalogdata.Cpus.Add(new Cpu("Intel Core i5-12400F OEM", 12499m, 65, "LGA1700", 6, 12, 2.5m, false));
                catalogdata.Cpus.Add(new Cpu("Intel Core i5-12600KF OEM", 16999m, 125, "LGA1700", 10, 16, 3.7m, false));
                catalogdata.Cpus.Add(new Cpu("Intel Core i5-13400F OEM", 15999m, 65, "LGA1700", 10, 16, 2.5m, false));
                catalogdata.Cpus.Add(new Cpu("Intel Core i5-13600KF OEM", 23999m, 125, "LGA1700", 14, 20, 3.5m, false));
                catalogdata.Cpus.Add(new Cpu("Intel Core i5-14400F OEM", 17999m, 65, "LGA1700", 10, 16, 2.5m, false));
                catalogdata.Cpus.Add(new Cpu("Intel Core i5-14600KF OEM", 25999m, 125, "LGA1700", 14, 20, 3.5m, false));
                catalogdata.Cpus.Add(new Cpu("Intel Core i7-12700KF OEM", 24999m, 125, "LGA1700", 12, 20, 3.6m, false));
                catalogdata.Cpus.Add(new Cpu("Intel Core i7-13700KF OEM", 33999m, 125, "LGA1700", 16, 24, 3.4m, false));
                catalogdata.Cpus.Add(new Cpu("Intel Core i7-14700KF OEM", 38999m, 125, "LGA1700", 20, 28, 3.4m, false));
                catalogdata.Cpus.Add(new Cpu("Intel Core i9-14900KF OEM", 54999m, 125, "LGA1700", 24, 32, 3.2m, false));
                // LGA1851
                catalogdata.Cpus.Add(new Cpu("Intel Core Ultra 5 245KF OEM", 31999m, 125, "LGA1851", 14, 14, 4.2m, false));
                catalogdata.Cpus.Add(new Cpu("Intel Core Ultra 7 265KF OEM", 41999m, 125, "LGA1851", 20, 20, 3.9m, false));
                // AM4
                catalogdata.Cpus.Add(new Cpu("AMD Athlon 3000G OEM", 4499m, 35, "AM4", 2, 4, 3.5m, true));
                catalogdata.Cpus.Add(new Cpu("AMD Ryzen 3 3200G OEM", 6499m, 65, "AM4", 4, 4, 3.6m, true));
                catalogdata.Cpus.Add(new Cpu("AMD Ryzen 3 4100 OEM", 6999m, 65, "AM4", 4, 8, 3.8m, false));
                catalogdata.Cpus.Add(new Cpu("AMD Ryzen 5 3600 OEM", 8499m, 65, "AM4", 6, 12, 3.6m, false));
                catalogdata.Cpus.Add(new Cpu("AMD Ryzen 5 4500 OEM", 7999m, 65, "AM4", 6, 12, 3.6m, false));
                catalogdata.Cpus.Add(new Cpu("AMD Ryzen 5 5500 OEM", 9299m, 65, "AM4", 6, 12, 3.6m, false));
                catalogdata.Cpus.Add(new Cpu("AMD Ryzen 5 5600 OEM", 11499m, 65, "AM4", 6, 12, 3.5m, false));
                catalogdata.Cpus.Add(new Cpu("AMD Ryzen 5 5600X OEM", 12999m, 65, "AM4", 6, 12, 3.7m, false));
                catalogdata.Cpus.Add(new Cpu("AMD Ryzen 5 5600G OEM", 12499m, 65, "AM4", 6, 12, 3.9m, true));
                catalogdata.Cpus.Add(new Cpu("AMD Ryzen 7 5700X OEM", 16499m, 65, "AM4", 8, 16, 3.4m, false));
                catalogdata.Cpus.Add(new Cpu("AMD Ryzen 7 5700X3D OEM", 22999m, 105, "AM4", 8, 16, 3.0m, false));
                catalogdata.Cpus.Add(new Cpu("AMD Ryzen 7 5800X OEM", 18999m, 105, "AM4", 8, 16, 3.8m, false));
                catalogdata.Cpus.Add(new Cpu("AMD Ryzen 7 5800X3D OEM", 31999m, 105, "AM4", 8, 16, 3.4m, false));
                catalogdata.Cpus.Add(new Cpu("AMD Ryzen 9 5900X OEM", 26999m, 105, "AM4", 12, 24, 3.7m, false));
                catalogdata.Cpus.Add(new Cpu("AMD Ryzen 9 5950X OEM", 35999m, 105, "AM4", 16, 32, 3.4m, false));
                // AM5
                catalogdata.Cpus.Add(new Cpu("AMD Ryzen 5 7500F OEM", 15999m, 65, "AM5", 6, 12, 3.7m, false));
                catalogdata.Cpus.Add(new Cpu("AMD Ryzen 5 7600 OEM", 18499m, 65, "AM5", 6, 12, 3.8m, true));
                catalogdata.Cpus.Add(new Cpu("AMD Ryzen 5 7600X OEM", 20499m, 105, "AM5", 6, 12, 4.7m, true));
                catalogdata.Cpus.Add(new Cpu("AMD Ryzen 5 8400F OEM", 14499m, 65, "AM5", 6, 12, 4.2m, false));
                catalogdata.Cpus.Add(new Cpu("AMD Ryzen 5 8600G OEM", 19999m, 65, "AM5", 6, 12, 4.3m, true));
                catalogdata.Cpus.Add(new Cpu("AMD Ryzen 5 9600X OEM", 25999m, 65, "AM5", 6, 12, 3.9m, true));
                catalogdata.Cpus.Add(new Cpu("AMD Ryzen 7 7700 OEM", 24999m, 65, "AM5", 8, 16, 3.8m, true));
                catalogdata.Cpus.Add(new Cpu("AMD Ryzen 7 7700X OEM", 27999m, 105, "AM5", 8, 16, 4.5m, true));
                catalogdata.Cpus.Add(new Cpu("AMD Ryzen 7 7800X3D OEM", 41999m, 120, "AM5", 8, 16, 4.2m, true));
                catalogdata.Cpus.Add(new Cpu("AMD Ryzen 7 9700X OEM", 34999m, 65, "AM5", 8, 16, 3.8m, true));
                catalogdata.Cpus.Add(new Cpu("AMD Ryzen 7 9800X3D OEM", 52999m, 120, "AM5", 8, 16, 4.7m, true));
                catalogdata.Cpus.Add(new Cpu("AMD Ryzen 9 7900 OEM", 35999m, 65, "AM5", 12, 24, 3.7m, true));
                catalogdata.Cpus.Add(new Cpu("AMD Ryzen 9 7950X OEM", 49999m, 170, "AM5", 16, 32, 4.5m, true));
                catalogdata.Cpus.Add(new Cpu("AMD Ryzen 9 9900X OEM", 45999m, 120, "AM5", 12, 24, 4.4m, true));
                // ВИДЕОКАРТЫ
                catalogdata.Gpus.Add(new Gpu("MSI GeForce GT 1030 AERO ITX 2G OC", 8499m, 30, 2, "GDDR5"));
                catalogdata.Gpus.Add(new Gpu("ASUS GeForce GTX 1050 Ti Phoenix", 13999m, 75, 4, "GDDR5"));
                catalogdata.Gpus.Add(new Gpu("GIGABYTE GeForce GTX 1650 D6 WINDFORCE OC", 15999m, 75, 4, "GDDR6"));
                catalogdata.Gpus.Add(new Gpu("Palit GeForce GTX 1660 SUPER GamingPro", 19999m, 125, 6, "GDDR6"));
                catalogdata.Gpus.Add(new Gpu("ASRock AMD Radeon RX 6400 Challenger ITX", 14499m, 53, 4, "GDDR6"));
                catalogdata.Gpus.Add(new Gpu("Sapphire AMD Radeon RX 6500 XT PULSE", 16999m, 107, 4, "GDDR6"));
                catalogdata.Gpus.Add(new Gpu("MSI GeForce RTX 3050 VENTUS 2X XS OC", 22999m, 115, 8, "GDDR6"));
                catalogdata.Gpus.Add(new Gpu("Palit GeForce RTX 3050 StormX 6GB", 19499m, 70, 6, "GDDR6"));
                catalogdata.Gpus.Add(new Gpu("Palit GeForce RTX 3060 Dual OC (LHR)", 29999m, 170, 12, "GDDR6"));
                catalogdata.Gpus.Add(new Gpu("GIGABYTE GeForce RTX 3060 EAGLE OC", 31499m, 170, 12, "GDDR6"));
                catalogdata.Gpus.Add(new Gpu("MSI GeForce RTX 3060 Ti VENTUS 2X OC", 34999m, 200, 8, "GDDR6"));
                catalogdata.Gpus.Add(new Gpu("MSI GeForce RTX 4060 VENTUS 2X BLACK OC", 34999m, 115, 8, "GDDR6"));
                catalogdata.Gpus.Add(new Gpu("GIGABYTE GeForce RTX 4060 EAGLE OC", 36999m, 115, 8, "GDDR6"));
                catalogdata.Gpus.Add(new Gpu("ASUS Dual GeForce RTX 4060 OC Edition", 38499m, 115, 8, "GDDR6"));
                catalogdata.Gpus.Add(new Gpu("Palit GeForce RTX 4060 Ti Dual", 43999m, 160, 8, "GDDR6"));
                catalogdata.Gpus.Add(new Gpu("MSI GeForce RTX 4060 Ti VENTUS 3X OC 16GB", 51999m, 165, 16, "GDDR6"));
                catalogdata.Gpus.Add(new Gpu("Palit GeForce RTX 5060 Dual", 41999m, 130, 8, "GDDR7"));
                catalogdata.Gpus.Add(new Gpu("MSI GeForce RTX 5060 Ti VENTUS 2X OC", 52999m, 165, 16, "GDDR7"));
                catalogdata.Gpus.Add(new Gpu("Sapphire AMD Radeon RX 6600 PULSE", 23999m, 132, 8, "GDDR6"));
                catalogdata.Gpus.Add(new Gpu("ASRock AMD Radeon RX 6600 Challenger D", 23499m, 132, 8, "GDDR6"));
                catalogdata.Gpus.Add(new Gpu("PowerColor AMD Radeon RX 6650 XT Fighter", 27999m, 176, 8, "GDDR6"));
                catalogdata.Gpus.Add(new Gpu("Sapphire AMD Radeon RX 7600 PULSE", 30999m, 165, 8, "GDDR6"));
                catalogdata.Gpus.Add(new Gpu("GIGABYTE AMD Radeon RX 7600 XT GAMING OC", 38999m, 190, 16, "GDDR6"));
                catalogdata.Gpus.Add(new Gpu("Palit GeForce RTX 3070 GamingPro", 41999m, 220, 8, "GDDR6"));
                catalogdata.Gpus.Add(new Gpu("GIGABYTE GeForce RTX 4070 WINDFORCE OC", 61999m, 200, 12, "GDDR6X"));
                catalogdata.Gpus.Add(new Gpu("MSI GeForce RTX 4070 VENTUS 3X E OC", 63999m, 200, 12, "GDDR6X"));
                catalogdata.Gpus.Add(new Gpu("Palit GeForce RTX 4070 SUPER Dual", 68999m, 220, 12, "GDDR6X"));
                catalogdata.Gpus.Add(new Gpu("ASUS TUF Gaming GeForce RTX 4070 SUPER OC", 74999m, 220, 12, "GDDR6X"));
                catalogdata.Gpus.Add(new Gpu("GIGABYTE GeForce RTX 4070 Ti SUPER WINDFORCE OC", 89999m, 285, 16, "GDDR6X"));
                catalogdata.Gpus.Add(new Gpu("MSI GeForce RTX 4070 Ti SUPER GAMING X SLIM", 94999m, 285, 16, "GDDR6X"));
                catalogdata.Gpus.Add(new Gpu("Palit GeForce RTX 5070 GamingPro", 72999m, 250, 12, "GDDR7"));
                catalogdata.Gpus.Add(new Gpu("MSI GeForce RTX 5070 Ti VENTUS 3X OC", 95999m, 300, 16, "GDDR7"));
                catalogdata.Gpus.Add(new Gpu("Sapphire AMD Radeon RX 6700 XT PULSE", 37999m, 230, 12, "GDDR6"));
                catalogdata.Gpus.Add(new Gpu("Sapphire AMD Radeon RX 6750 XT PULSE", 40999m, 250, 12, "GDDR6"));
                catalogdata.Gpus.Add(new Gpu("ASRock AMD Radeon RX 7700 XT Challenger OC", 47999m, 245, 12, "GDDR6"));
                catalogdata.Gpus.Add(new Gpu("Sapphire AMD Radeon RX 7700 XT PURE", 50999m, 245, 12, "GDDR6"));
                catalogdata.Gpus.Add(new Gpu("Sapphire AMD Radeon RX 7800 XT PULSE", 56999m, 263, 16, "GDDR6"));
                catalogdata.Gpus.Add(new Gpu("GIGABYTE AMD Radeon RX 7800 XT GAMING OC", 58999m, 263, 16, "GDDR6"));
                catalogdata.Gpus.Add(new Gpu("PowerColor AMD Radeon RX 7900 GRE Fighter", 63999m, 260, 16, "GDDR6"));
                catalogdata.Gpus.Add(new Gpu("Palit GeForce RTX 4080 SUPER JetStream OC", 114999m, 320, 16, "GDDR6X"));
                catalogdata.Gpus.Add(new Gpu("MSI GeForce RTX 4080 SUPER GAMING X SLIM", 122999m, 320, 16, "GDDR6X"));
                catalogdata.Gpus.Add(new Gpu("GIGABYTE GeForce RTX 4090 WINDFORCE V2", 199999m, 450, 24, "GDDR6X"));
                catalogdata.Gpus.Add(new Gpu("ASUS ROG Strix GeForce RTX 4090 OC Edition", 229999m, 450, 24, "GDDR6X"));
                catalogdata.Gpus.Add(new Gpu("MSI GeForce RTX 5080 VENTUS 3X OC", 134999m, 360, 16, "GDDR7"));
                catalogdata.Gpus.Add(new Gpu("ASUS TUF Gaming GeForce RTX 5090 OC", 259999m, 575, 32, "GDDR7"));
                catalogdata.Gpus.Add(new Gpu("Sapphire AMD Radeon RX 7900 XT PULSE", 79999m, 315, 20, "GDDR6"));
                catalogdata.Gpus.Add(new Gpu("ASRock AMD Radeon RX 7900 XT Phantom Gaming", 82999m, 315, 20, "GDDR6"));
                catalogdata.Gpus.Add(new Gpu("Sapphire AMD Radeon RX 7900 XTX PULSE", 104999m, 355, 24, "GDDR6"));
                catalogdata.Gpus.Add(new Gpu("Sapphire AMD Radeon RX 7900 XTX NITRO+", 114999m, 355, 24, "GDDR6"));
                catalogdata.Gpus.Add(new Gpu("PowerColor AMD Radeon RX 7900 XTX Hellhound", 107999m, 355, 24, "GDDR6"));
                // DDR3
                catalogdata.Rams.Add(new Ram("Kingston HyperX FURY Black 4 ГБ", 999m, 2, "DDR3", 4, 1.6m, 1));
                catalogdata.Rams.Add(new Ram("Crucial 8 ГБ DDR3", 1499m, 3, "DDR3", 8, 1.6m, 1));
                catalogdata.Rams.Add(new Ram("Kingston HyperX FURY Black 8 ГБ (2x4)", 1899m, 4, "DDR3", 8, 1.6m, 2));
                catalogdata.Rams.Add(new Ram("Patriot Viper 3 16 ГБ (2x8)", 2899m, 6, "DDR3", 16, 1.866m, 2));
                catalogdata.Rams.Add(new Ram("Kingston HyperX Savage 16 ГБ (2x8)", 3199m, 6, "DDR3", 16, 1.866m, 2));
                // DDR4
                catalogdata.Rams.Add(new Ram("Kingston FURY Beast Black 8 ГБ", 2499m, 3, "DDR4", 8, 3.2m, 1));
                catalogdata.Rams.Add(new Ram("ADATA XPG GAMMIX D35 8 ГБ", 2399m, 3, "DDR4", 8, 3.2m, 1));
                catalogdata.Rams.Add(new Ram("Patriot Viper Steel 8 ГБ", 2299m, 3, "DDR4", 8, 3.2m, 1));
                catalogdata.Rams.Add(new Ram("Crucial Basics 8 ГБ", 1999m, 3, "DDR4", 8, 2.666m, 1));
                catalogdata.Rams.Add(new Ram("Samsung 8 ГБ", 2199m, 3, "DDR4", 8, 3.2m, 1));
                catalogdata.Rams.Add(new Ram("Kingston FURY Beast Black 16 ГБ (2x8)", 4699m, 6, "DDR4", 16, 3.2m, 2));
                catalogdata.Rams.Add(new Ram("ADATA XPG GAMMIX D35 16 ГБ (2x8)", 4499m, 6, "DDR4", 16, 3.2m, 2));
                catalogdata.Rams.Add(new Ram("G.Skill AEGIS 16 ГБ (2x8)", 3999m, 6, "DDR4", 16, 3.2m, 2));
                catalogdata.Rams.Add(new Ram("G.Skill RIPJAWS V 16 ГБ (2x8)", 4599m, 6, "DDR4", 16, 3.6m, 2));
                catalogdata.Rams.Add(new Ram("Corsair Vengeance LPX 16 ГБ (2x8)", 4999m, 6, "DDR4", 16, 3.2m, 2));
                catalogdata.Rams.Add(new Ram("Patriot Viper Elite II 16 ГБ (2x8)", 4299m, 6, "DDR4", 16, 3.6m, 2));
                catalogdata.Rams.Add(new Ram("Kingston FURY Renegade 16 ГБ (2x8)", 5499m, 6, "DDR4", 16, 3.6m, 2));
                catalogdata.Rams.Add(new Ram("ADATA XPG SPECTRIX D41 RGB 16 ГБ (2x8)", 5199m, 8, "DDR4", 16, 3.2m, 2));
                catalogdata.Rams.Add(new Ram("Kingston FURY Beast Black 32 ГБ (2x16)", 7999m, 8, "DDR4", 32, 3.2m, 2));
                catalogdata.Rams.Add(new Ram("ADATA XPG GAMMIX D35 32 ГБ (2x16)", 7499m, 8, "DDR4", 32, 3.2m, 2));
                catalogdata.Rams.Add(new Ram("G.Skill RIPJAWS V 32 ГБ (2x16)", 7899m, 8, "DDR4", 32, 3.6m, 2));
                catalogdata.Rams.Add(new Ram("Kingston FURY Renegade 32 ГБ (2x16)", 8999m, 8, "DDR4", 32, 3.6m, 2));
                catalogdata.Rams.Add(new Ram("Corsair Vengeance RGB PRO 32 ГБ (2x16)", 9499m, 10, "DDR4", 32, 3.6m, 2));
                catalogdata.Rams.Add(new Ram("Patriot Viper Steel 32 ГБ (2x16)", 7399m, 8, "DDR4", 32, 3.6m, 2));
                catalogdata.Rams.Add(new Ram("Kingston FURY Beast Black 64 ГБ (2x32)", 15499m, 10, "DDR4", 64, 3.2m, 2));
                catalogdata.Rams.Add(new Ram("G.Skill RIPJAWS V 64 ГБ (2x32)", 14999m, 10, "DDR4", 64, 3.6m, 2));
                catalogdata.Rams.Add(new Ram("ADATA XPG GAMMIX D35 64 ГБ (4x16)", 14899m, 16, "DDR4", 64, 3.2m, 4));
                // DDR5
                catalogdata.Rams.Add(new Ram("Kingston FURY Beast Black 8 ГБ DDR5", 3499m, 4, "DDR5", 8, 5.2m, 1));
                catalogdata.Rams.Add(new Ram("ADATA XPG Lancer Blade 16 ГБ", 5499m, 5, "DDR5", 16, 5.6m, 1));
                catalogdata.Rams.Add(new Ram("Kingston FURY Beast Black 16 ГБ", 5999m, 5, "DDR5", 16, 5.6m, 1));
                catalogdata.Rams.Add(new Ram("Crucial 16 ГБ DDR5", 4799m, 5, "DDR5", 16, 4.8m, 1));
                catalogdata.Rams.Add(new Ram("Patriot Viper Venom 16 ГБ", 5299m, 5, "DDR5", 16, 5.6m, 1));
                catalogdata.Rams.Add(new Ram("Kingston FURY Beast Black 16 ГБ (2x8)", 6999m, 8, "DDR5", 16, 5.2m, 2));
                catalogdata.Rams.Add(new Ram("ADATA XPG Lancer Blade 16 ГБ (2x8)", 6799m, 8, "DDR5", 16, 5.6m, 2));
                catalogdata.Rams.Add(new Ram("Kingston FURY Beast Black 32 ГБ (2x16)", 10999m, 10, "DDR5", 32, 5.6m, 2));
                catalogdata.Rams.Add(new Ram("Kingston FURY Beast Black 32 ГБ (2x16) 6000", 11999m, 10, "DDR5", 32, 6.0m, 2));
                catalogdata.Rams.Add(new Ram("ADATA XPG Lancer Blade 32 ГБ (2x16)", 10499m, 10, "DDR5", 32, 6.0m, 2));
                catalogdata.Rams.Add(new Ram("ADATA XPG Lancer RGB 32 ГБ (2x16)", 12499m, 12, "DDR5", 32, 6.0m, 2));
                catalogdata.Rams.Add(new Ram("G.Skill Flare X5 32 ГБ (2x16)", 11499m, 10, "DDR5", 32, 6.0m, 2));
                catalogdata.Rams.Add(new Ram("G.Skill Ripjaws S5 32 ГБ (2x16)", 11299m, 10, "DDR5", 32, 6.0m, 2));
                catalogdata.Rams.Add(new Ram("G.Skill Trident Z5 Neo RGB 32 ГБ (2x16)", 13999m, 12, "DDR5", 32, 6.0m, 2));
                catalogdata.Rams.Add(new Ram("Team Group T-Create Expert 32 ГБ (2x16)", 10899m, 10, "DDR5", 32, 6.0m, 2));
                catalogdata.Rams.Add(new Ram("Team Group T-Force Delta RGB 32 ГБ (2x16)", 12299m, 12, "DDR5", 32, 6.0m, 2));
                catalogdata.Rams.Add(new Ram("Corsair Vengeance 32 ГБ (2x16)", 12499m, 10, "DDR5", 32, 6.0m, 2));
                catalogdata.Rams.Add(new Ram("Patriot Viper Venom 32 ГБ (2x16)", 10299m, 10, "DDR5", 32, 6.0m, 2));
                catalogdata.Rams.Add(new Ram("Kingston FURY Renegade 32 ГБ (2x16)", 13499m, 10, "DDR5", 32, 6.4m, 2));
                catalogdata.Rams.Add(new Ram("G.Skill Trident Z5 RGB 32 ГБ (2x16) 6400", 14999m, 12, "DDR5", 32, 6.4m, 2));
                catalogdata.Rams.Add(new Ram("ADATA XPG Lancer Blade 48 ГБ (2x24)", 16999m, 12, "DDR5", 48, 6.0m, 2));
                catalogdata.Rams.Add(new Ram("Kingston FURY Beast Black 64 ГБ (2x32)", 21999m, 12, "DDR5", 64, 5.6m, 2));
                catalogdata.Rams.Add(new Ram("ADATA XPG Lancer Blade 64 ГБ (2x32)", 20999m, 12, "DDR5", 64, 6.0m, 2));
                catalogdata.Rams.Add(new Ram("G.Skill Flare X5 64 ГБ (2x32)", 21499m, 12, "DDR5", 64, 6.0m, 2));
                catalogdata.Rams.Add(new Ram("G.Skill Trident Z5 Neo RGB 64 ГБ (2x32)", 24999m, 14, "DDR5", 64, 6.0m, 2));
                catalogdata.Rams.Add(new Ram("Corsair Vengeance 64 ГБ (2x32)", 23999m, 12, "DDR5", 64, 6.0m, 2));
                catalogdata.Rams.Add(new Ram("Team Group T-Create Expert 64 ГБ (2x32)", 20499m, 12, "DDR5", 64, 6.0m, 2));
                catalogdata.Rams.Add(new Ram("Kingston FURY Beast Black 64 ГБ (4x16)", 22999m, 20, "DDR5", 64, 5.2m, 4));
                // БЛОКИ ПИТАНИЯ
                catalogdata.Powersupplies.Add(new Powersupply("DEEPCOOL PF750", 4599m, 750));
                catalogdata.Powersupplies.Add(new Powersupply("AeroCool VX PLUS 400W", 2299m, 400));
                catalogdata.Powersupplies.Add(new Powersupply("Chieftec Value APB-400B8", 2799m, 400));
                catalogdata.Powersupplies.Add(new Powersupply("AeroCool VX PLUS 500W", 2699m, 500));
                catalogdata.Powersupplies.Add(new Powersupply("DEEPCOOL PF500", 3499m, 500));
                catalogdata.Powersupplies.Add(new Powersupply("be quiet! SYSTEM POWER 10 550W", 5499m, 550));
                catalogdata.Powersupplies.Add(new Powersupply("MSI MAG A550BN", 4799m, 550));
                catalogdata.Powersupplies.Add(new Powersupply("Cougar XTC550", 4199m, 550));
                catalogdata.Powersupplies.Add(new Powersupply("DEEPCOOL PF600", 3899m, 600));
                catalogdata.Powersupplies.Add(new Powersupply("Cougar VTE600", 4599m, 600));
                catalogdata.Powersupplies.Add(new Powersupply("Chieftec Proton BDF-600S", 5799m, 600));
                catalogdata.Powersupplies.Add(new Powersupply("DEEPCOOL PK650D", 5499m, 650));
                catalogdata.Powersupplies.Add(new Powersupply("MSI MAG A650BN", 5699m, 650));
                catalogdata.Powersupplies.Add(new Powersupply("be quiet! SYSTEM POWER 10 650W", 6499m, 650));
                catalogdata.Powersupplies.Add(new Powersupply("MONTECH GAMMA II 650", 6799m, 650));
                catalogdata.Powersupplies.Add(new Powersupply("Cougar GEX650", 7499m, 650));
                catalogdata.Powersupplies.Add(new Powersupply("DEEPCOOL PF700", 4399m, 700));
                catalogdata.Powersupplies.Add(new Powersupply("Chieftec Chieftronic PowerUp 750W", 8499m, 750));
                catalogdata.Powersupplies.Add(new Powersupply("DEEPCOOL PK750D", 6299m, 750));
                catalogdata.Powersupplies.Add(new Powersupply("DEEPCOOL DQ750-M-V2L", 8999m, 750));
                catalogdata.Powersupplies.Add(new Powersupply("MONTECH CENTURY G5 750", 8799m, 750));
                catalogdata.Powersupplies.Add(new Powersupply("MSI MPG A750GF", 9999m, 750));
                catalogdata.Powersupplies.Add(new Powersupply("Corsair RM750e", 11499m, 750));
                catalogdata.Powersupplies.Add(new Powersupply("be quiet! PURE POWER 12 M 750W", 12499m, 750));
                catalogdata.Powersupplies.Add(new Powersupply("DEEPCOOL PQ850M", 10999m, 850));
                catalogdata.Powersupplies.Add(new Powersupply("MONTECH TITAN GOLD 850", 12999m, 850));
                catalogdata.Powersupplies.Add(new Powersupply("MSI MPG A850G PCIE5", 13499m, 850));
                catalogdata.Powersupplies.Add(new Powersupply("Corsair RM850x", 14999m, 850));
                catalogdata.Powersupplies.Add(new Powersupply("be quiet! STRAIGHT POWER 12 850W", 16999m, 850));
                catalogdata.Powersupplies.Add(new Powersupply("DEEPCOOL PX1000G", 15999m, 1000));
                catalogdata.Powersupplies.Add(new Powersupply("MSI MPG A1000G PCIE5", 16499m, 1000));
                catalogdata.Powersupplies.Add(new Powersupply("Corsair RM1000e", 17499m, 1000));
                catalogdata.Powersupplies.Add(new Powersupply("be quiet! DARK POWER 13 1000W", 24999m, 1000));
                catalogdata.Powersupplies.Add(new Powersupply("ASUS ROG THOR 1200P2 GAMING", 34999m, 1200));
                // КОРПУСЫ
                // Mini-ITX
                catalogdata.Cases.Add(new Case("Cooler Master MasterBox NR200P", 8999m, "Mini-ITX"));
                catalogdata.Cases.Add(new Case("Lian Li A4-H2O X4", 13999m, "Mini-ITX"));
                catalogdata.Cases.Add(new Case("Fractal Design Terra", 18999m, "Mini-ITX"));
                catalogdata.Cases.Add(new Case("NZXT H1 V2", 24999m, "Mini-ITX"));
                catalogdata.Cases.Add(new Case("JONSBO V8", 7499m, "Mini-ITX"));
                // Micro-ATX
                catalogdata.Cases.Add(new Case("DEXP DC-101B", 2199m, "Micro-ATX"));
                catalogdata.Cases.Add(new Case("AeroCool CS-107", 2999m, "Micro-ATX"));
                catalogdata.Cases.Add(new Case("ZALMAN T6", 3299m, "Micro-ATX"));
                catalogdata.Cases.Add(new Case("DEEPCOOL MATREXX 30", 3499m, "Micro-ATX"));
                catalogdata.Cases.Add(new Case("ARDOR GAMING Rare Minicase MS2", 3799m, "Micro-ATX"));
                catalogdata.Cases.Add(new Case("DEEPCOOL MACUBE 110", 4499m, "Micro-ATX"));
                catalogdata.Cases.Add(new Case("MONTECH AIR 100 LITE", 4699m, "Micro-ATX"));
                catalogdata.Cases.Add(new Case("ASUS Prime AP201", 7499m, "Micro-ATX"));
                catalogdata.Cases.Add(new Case("Lian Li LANCOOL 205M MESH", 6999m, "Micro-ATX"));
                catalogdata.Cases.Add(new Case("JONSBO D31 MESH", 6499m, "Micro-ATX"));
                // Standart-ATX
                catalogdata.Cases.Add(new Case("ZALMAN N5 OF", 4299m, "Standart-ATX"));
                catalogdata.Cases.Add(new Case("DEEPCOOL CC560", 4999m, "Standart-ATX"));
                catalogdata.Cases.Add(new Case("Cougar Duoface RGB", 5999m, "Standart-ATX"));
                catalogdata.Cases.Add(new Case("MONTECH AIR 903 BASE", 6499m, "Standart-ATX"));
                catalogdata.Cases.Add(new Case("ZALMAN Z10", 6999m, "Standart-ATX"));
                catalogdata.Cases.Add(new Case("DEEPCOOL CH510", 6799m, "Standart-ATX"));
                catalogdata.Cases.Add(new Case("ARDOR GAMING Crystal CC1", 6299m, "Standart-ATX"));
                catalogdata.Cases.Add(new Case("NZXT H5 Flow", 9499m, "Standart-ATX"));
                catalogdata.Cases.Add(new Case("Lian Li LANCOOL 216", 10499m, "Standart-ATX"));
                catalogdata.Cases.Add(new Case("Fractal Design Pop Air", 9999m, "Standart-ATX"));
                catalogdata.Cases.Add(new Case("be quiet! PURE BASE 500DX", 11499m, "Standart-ATX"));
                catalogdata.Cases.Add(new Case("Corsair 4000D AIRFLOW", 10999m, "Standart-ATX"));
                catalogdata.Cases.Add(new Case("NZXT H7 Flow", 13499m, "Standart-ATX"));
                catalogdata.Cases.Add(new Case("Lian Li O11 Dynamic EVO", 16999m, "Standart-ATX"));
                catalogdata.Cases.Add(new Case("Fractal Design North", 15999m, "Standart-ATX"));

                SaveComponents(catalogdata);
                return catalogdata;
            }
            else
            {
                string json = File.ReadAllText("catalog.json");
                return JsonSerializer.Deserialize<CatalogData>(json)!;
            } 
        }
        public void SaveBuild(List<PCBuild> builds)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            };
            string json = JsonSerializer.Serialize(builds, options);
            File.WriteAllText("builds.json", json);
        }
        public List<PCBuild> LoadBuild()
        {
            if (!File.Exists("builds.json"))
            {
                var builds = new List<PCBuild>();
                var build = new PCBuild();
                build.Name = "Базовая сборка";
                build.Motherboard = new Motherboard("MSI PRO H610M-E DDR4", 7499m, 35, "LGA1700", 2, "DDR4", "Micro-ATX");
                build.Cpu = new Cpu("Intel Core i3-12100F OEM", 8499m, 58, "LGA1700", 4, 8, 3.3m, false);
                build.Gpu = new Gpu("GIGABYTE GeForce GTX 1650 D6 WINDFORCE OC", 15999m, 75, 4, "GDDR6");
                build.Ram = new Ram("Kingston FURY Beast Black 16 ГБ (2x8)", 4699m, 6, "DDR4", 16, 3.2m, 2);
                build.Powersupply = new Powersupply("DEEPCOOL PF500", 3499m, 500);
                build.Case = new Case("ZALMAN T6", 3299m, "Micro-ATX");
                builds.Add(build);
                SaveBuild(builds);
                return builds;
            }
            else
            {
                string json = File.ReadAllText("builds.json");
                return JsonSerializer.Deserialize<List<PCBuild>>(json)!;
            }
        }
    }
}
