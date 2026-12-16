using Spectre.Console;

namespace PCConfigurator
{
    public class ConsoleUI
    {
        private readonly StorageService storage;
        private readonly CatalogData catalog;
        private readonly List<PCBuild> builds;
        private bool onlyCompatible = false; // Фильтр

        public ConsoleUI(StorageService storage, CatalogData catalog, List<PCBuild> builds)
        {
            this.storage = storage;
            this.catalog = catalog;
            this.builds = builds;
        }

        private T CreateMenu<T>(IEnumerable<T> choices, Func<T, string>? converter = null) // Метод принимает список любых элементов (T) и необязательное правило перевода их в текст
        {
            var prompt = new SelectionPrompt<T>().AddChoices(choices); // Меню выбора
            if (converter != null) prompt.UseConverter(converter);
            return AnsiConsole.Prompt(prompt); // Отрисовка меню и возврат выбранного пользователем объекта
        }

        private T Pick<T>(List<T> all, PCBuild build) where T : Component // Метод выбора любой детали (T — это наследник Component)
        {
            var list = onlyCompatible // Проверяем, включен ли фильтр совместимости
                ? all.FindAll(x => build.GetSelectedComponents().TrueForAll(s => x.IsCompatibleWith(s, out _) && s.IsCompatibleWith(x, out _))) // Если включен - из all проверяемые детали (x), которые совместимы в обе стороны со всеми уже выбранными деталями (s) (out для возврата bool и string одновременно, _ отбрасывает string)
                : all; // Иначе - весь список 
            return CreateMenu(list.Count > 0 ? list : all, x => $"{x.Name} ({x.GetCharacteristics()}) - {x.Price} Р"); // Если подходящих деталей > 0, показываем их (list), иначе весь каталог (all), и возвращаем выбранную деталь
        }

        private void ShowBuildInfo(PCBuild build)
        {
            AnsiConsole.Clear();
            AnsiConsole.MarkupLine($"[bold]Сборка: {build.Name}[/]");

            var table = new Table();
            table.Border(TableBorder.Rounded);
            table.AddColumns("Название", "Характеристики", "Цена");

            foreach (var item in build.GetSelectedComponents()) // Добавленные детали в сборку
            {
                table.AddRow(item.Name, item.GetCharacteristics(), $"{item.Price} руб.");
            }
            AnsiConsole.Write(table);

            AnsiConsole.MarkupLine($"Итоговая цена: [green]{build.GetTotalPrice()} Р[/]");
            AnsiConsole.MarkupLine($"Потребление: [yellow]{build.GetTotalPowerWatts()} Вт[/]");
            if (build.Powersupply != null)
            {
                AnsiConsole.MarkupLine($"Вырабатываемое электричество: [yellow]{build.Powersupply.MaxWatts} Вт[/]");
            }
            else
            {
                AnsiConsole.MarkupLine($"Вырабатываемое электричество: [yellow]0 Вт[/]");
            }

            var errors = build.CheckCompatibility(); // Проверка совместимости, возврат списка ошибок
            if (errors.Count > 0) // Если список ошибок не пустой (больше 0)
            {
                AnsiConsole.MarkupLine("[red]Ошибки совместимости:[/]");
                foreach (var error in errors)
                {
                    AnsiConsole.MarkupLine($"[red]- {error}[/]");
                }
            }
        }

        private void AddComponentMenu(PCBuild build)
        {
            while (true)
            {
                AnsiConsole.Clear();
                string filterButton = onlyCompatible ? "Фильтр совместимости: ВКЛ" : "Фильтр совместимости: ВЫКЛ";
                string componentClassChoice = CreateMenu(new[] { filterButton, "Материнская плата", "Процессор", "Видеокарта", "Оперативная память", "Блок питания", "Корпус", "Назад" });
                if (componentClassChoice == filterButton)
                {
                    onlyCompatible = !onlyCompatible; // Переключатель true на false и наоборот
                }
                else if (componentClassChoice == "Материнская плата")
                    build.Motherboard = Pick(catalog.Motherboards, build);
                else if (componentClassChoice == "Процессор")
                    build.Cpu = Pick(catalog.Cpus, build);
                else if (componentClassChoice == "Видеокарта")
                    build.Gpu = Pick(catalog.Gpus, build);
                else if (componentClassChoice == "Оперативная память")
                    build.Ram = Pick(catalog.Rams, build);
                else if (componentClassChoice == "Блок питания")
                    build.Powersupply = Pick(catalog.Powersupplies, build);
                else if (componentClassChoice == "Корпус")
                    build.Case = Pick(catalog.Cases, build);
                else
                {
                    break;
                }
            }
        }

        private void ChangePriceMenu(PCBuild build)
        {
            var components = build.GetSelectedComponents();
            if (components.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]Нет компонентов[/]");
                Thread.Sleep(1000);
            }
            else
            {
                Component selectedComponent = CreateMenu(components, x => $"{x.Name} ({x.Price} руб.)");
                decimal newPrice = AnsiConsole.Ask<decimal>("Введите новую цену:");
                if (newPrice < 0)
                {
                    AnsiConsole.MarkupLine("[red]Цена не может быть отрицательной[/]");
                    Thread.Sleep(1000);
                }
                else
                {
                    selectedComponent.UpdatePrice(newPrice);
                }
            }
        }

        private void Redactor(PCBuild build)
        {
            while (true) // Бесконечный цикл меню, чтобы после выбора одной детали не выкидывало в главное меню
            {
                ShowBuildInfo(build);

                string choice = CreateMenu(new[] { "Добавить компонент", "Изменить цену компонента", "Сохранить сборку", "Удалить сборку", "Назад" });
                if (choice == "Добавить компонент")
                {
                    AddComponentMenu(build);
                }
                else if (choice == "Изменить цену компонента")
                {
                    ChangePriceMenu(build);
                }
                else if (choice == "Сохранить сборку")
                {
                    if (!builds.Contains(build))
                    {
                        builds.Add(build); // Сборка в список в ОЗУ
                    }
                    storage.SaveBuild(builds); // Список сборок в хранилище в JSON
                }
                else if (choice == "Удалить сборку")
                {
                    bool confirm = AnsiConsole.Confirm($"Вы точно хотите удалить сборку {build.Name}?");
                    if (confirm == true)
                    {
                        builds.Remove(build);
                        storage.SaveBuild(builds); // Перезапись в память
                        AnsiConsole.Clear();
                        return;
                    } // else нет, так как Confirm выкинет на круг while
                }
                else if (choice == "Назад")
                {
                    AnsiConsole.Clear();
                    return;
                }
            }
        }

        private void MainMenuOption1Option1()
        {
            AnsiConsole.Clear();
            PCBuild build = new PCBuild(); // Пустой объект сборки
            build.Name = AnsiConsole.Ask<string>("Введите название сборки:");
            Redactor(build);
        }

        private void MainMenuOption1()
        {
            while (true)
            {
                string choice = CreateMenu(new[] { "Новая сборка", "Посмотреть сборки", "Назад" });
                if (choice == "Новая сборка")
                {
                    MainMenuOption1Option1();
                }
                if (choice == "Посмотреть сборки")
                {
                    if (builds.Count == 0)
                    {
                        AnsiConsole.MarkupLine("[red]Список сборок пуст[/]");
                        Thread.Sleep(1000);
                        string exit = CreateMenu(new[] { "Назад" });
                        if (exit == "Назад")
                        {
                            AnsiConsole.Clear();
                        }
                    }
                    else
                    {
                        while (true)
                        {
                            AnsiConsole.Clear();
                            var back = new PCBuild { Name = "Назад" }; // Объект-кнопка "Назад"
                            var list = new List<PCBuild>(builds) { back }; // Копия списка сборок + кнопка "Назад"
                            PCBuild selectedbuild = CreateMenu(list, x => x == back ? "Назад" : $"{x.Name} - {x.GetTotalPrice()}"); // Выбор из списка (если back -> текст "Назад", иначе имя и цена)
                            AnsiConsole.Clear();
                            if (selectedbuild == back) break;
                            Redactor(selectedbuild);
                        }
                    }
                }
                if (choice == "Назад")
                {
                    AnsiConsole.Clear();
                    break;
                }
            }
        }

        public void MainMenu()
        {
            while (true)
            {
                string choice = CreateMenu(new[] { "Собрать ПК", "Выход" });
                if (choice == "Собрать ПК")
                {
                    MainMenuOption1();
                }
                if (choice == "Выход")
                {
                    break;
                }
            }
        }
    }
}
