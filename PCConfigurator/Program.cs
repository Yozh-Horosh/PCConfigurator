using PCConfigurator;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var storage = new StorageService(); // Создание хранилища комплектующих и сборок
CatalogData catalog = storage.LoadComponents(); // Создание списка комплектующих из хранилища
List<PCBuild> builds = storage.LoadBuild(); // Создание списка сборок из хранилища

var ui = new ConsoleUI(storage, catalog, builds); // Создание консольного интерфейса
ui.MainMenu();
