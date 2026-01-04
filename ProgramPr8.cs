using System;
using System.Collections.Generic;

namespace Galeeva
{
    public class Product
    {
        public int Id {get; set;}            
        public string Name {get; set;}        
        public string Material {get; set;}    
        public string Series {get; set;}      
        public string Quality {get; set;}    

        public Product(int id, string name, string material, string series, string quality)
        {
            Id = id;
            Name = name;
            Material = material;
            Series = series;
            Quality = quality;
        }

        public override string ToString()
        {
            return $"{Id}: {Name} (материал: {Material}, серия: {Series}, качество: {Quality})";
        }
    }

    public class MyList<T>
    {
        private List<T> items = new List<T>();

        public void AddToEnd(T item)
        {
            items.Add(item);
            Console.WriteLine("ура элемент добавлен в конец");
        }

        public void InsertAtIndex(int index, T item)
        {
            if (index >= 0 && index <= items.Count)
            {
                items.Insert(index, item);
                Console.WriteLine($"элемент добавлен на позицию {index}");
            }
            else
            {
                Console.WriteLine("ошибка: вы ввели неверный индекс");
            }
        }

        public void UpdateAtIndex(int index, T newItem)
        {
            if (index >= 0 && index < items.Count)
            {
                items[index] = newItem;
                Console.WriteLine($"элемент на позиции {index} изменен");
            }
            else
            {
                Console.WriteLine("ошибка: вы ввели неверный индекс");
            }
        }

        public void RemoveLast()
        {
            if (items.Count > 0)
            {
                items.RemoveAt(items.Count - 1);
                Console.WriteLine("последний элемент удален");
            }
            else
            {
                Console.WriteLine("ошибка: список пуст");
            }
        }

        public void RemoveAtIndex(int index)
        {
            if (index >= 0 && index < items.Count)
            {
                items.RemoveAt(index);
                Console.WriteLine($"элемент на позиции {index} удален");
            }
            else
            {
                Console.WriteLine("ошибка: вы ввели неверный индекс");
            }
        }

        public int Count => items.Count;

        public void PrintAll()
        {
            Console.WriteLine($"\nвсего элементов: {items.Count}");
            for (int i = 0; i < items.Count; i++)
            {
                Console.WriteLine($"[{i}] {items[i]}");
            }
        }

        public void PrintAtIndex(int index)
        {
            if (index >= 0 && index < items.Count)
            {
                Console.WriteLine($"элемент на позиции {index}: {items[index]}");
            }
            else
            {
                Console.WriteLine("ошибка: вы ввели неверный индекс");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            MyList<Product> skateList = new MyList<Product>();

            skateList.AddToEnd(new Product(1, "коньки хоккейные", "пластик", "PROF", "высокое качество"));
            skateList.AddToEnd(new Product(2, "коньки фигурные", "кожа", "IDEA", "премиум качество"));
            skateList.AddToEnd(new Product(3, "коньки детские", "пластик", "FLOW", "среднее качество"));
            skateList.AddToEnd(new Product(4, "коньки тренировочные", "композит", "TRAIN", "высокое качество"));
            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\nменю управления");
                Console.WriteLine("1 добавить элемент в конец");
                Console.WriteLine("2 добавить элемент по индексу");
                Console.WriteLine("3 изменить элемент по индексу");
                Console.WriteLine("4 удалить последний элемент");
                Console.WriteLine("5 удалить элемент по индексу");
                Console.WriteLine("6 получить количество элементов");
                Console.WriteLine("7 вывести список");
                Console.WriteLine("8 вывести элемент по индексу");
                Console.WriteLine("9 выйти");
                Console.Write("\nвыберите любое действие: ");

                if (int.TryParse(Console.ReadLine(), out int choice))
                {
                    switch (choice)
                    {
                        case 1:
                            Console.WriteLine("\nвы выбрали добавление элемента в конец");
                            Console.Write(" введите номер изделия: ");
                            int id = int.Parse(Console.ReadLine());
                            Console.Write(" введите наименование: ");
                            string name = Console.ReadLine();
                            Console.Write(" введите материал: ");
                            string material = Console.ReadLine();
                            Console.Write(" введите серию: ");
                            string series = Console.ReadLine();
                            Console.Write(" введите качество: ");
                            string quality = Console.ReadLine();

                            skateList.AddToEnd(new Product(id, name, material, series, quality));
                            break;
                        case 2:
                            Console.WriteLine("\nвы выбрали добавление элемента по индексу");
                            Console.Write($" введите индекс (0-{skateList.Count}): ");
                            if (int.TryParse(Console.ReadLine(), out int insertIndex))
                            {
                                Console.Write(" введите номер изделия: ");
                                int id2 = int.Parse(Console.ReadLine());
                                Console.Write(" введите наименование: ");
                                string name2 = Console.ReadLine();
                                Console.Write(" введите материал: ");
                                string material2 = Console.ReadLine();
                                Console.Write(" введите серию: ");
                                string series2 = Console.ReadLine();
                                Console.Write(" введите качество: ");
                                string quality2 = Console.ReadLine();

                                skateList.InsertAtIndex(insertIndex, new Product(id2, name2, material2, series2, quality2));
                            }
                            else
                            {
                                Console.WriteLine("ошибка: введите число");
                            }
                            break;
                        case 3:
                            Console.WriteLine("\nвы выбрали изменение элемента по индексу");
                            skateList.PrintAll();
                            Console.Write("\n введите индекс элемента для изменения: ");
                            if (int.TryParse(Console.ReadLine(), out int updateIndex))
                            {
                                Console.Write(" введите новый номер изделия: ");
                                int id3 = int.Parse(Console.ReadLine());
                                Console.Write(" введите новое наименование: ");
                                string name3 = Console.ReadLine();
                                Console.Write(" введите новый материал: ");
                                string material3 = Console.ReadLine();
                                Console.Write(" введите новую серию: ");
                                string series3 = Console.ReadLine();
                                Console.Write(" введите новое качество: ");
                                string quality3 = Console.ReadLine();

                                skateList.UpdateAtIndex(updateIndex, new Product(id3, name3, material3, series3, quality3));
                            }
                            else
                            {
                                Console.WriteLine("ошибка: введите число");
                            }
                            break;

                        case 4:
                            Console.WriteLine("\nвы выбрали удаление последнего элемента");
                            skateList.RemoveLast();
                            break;
                        case 5: 
                            Console.WriteLine("\nвы выбрали удаление элемента по индексу");
                            skateList.PrintAll();
                            Console.Write("\n введите индекс элемента для удаления: ");
                            if (int.TryParse(Console.ReadLine(), out int removeIndex))
                            {
                                skateList.RemoveAtIndex(removeIndex);
                            }
                            else
                            {
                                Console.WriteLine("ошибка: введите число");
                            }
                            break;

                        case 6:
                            Console.WriteLine($"\nколичество элементов сейчас в списке: {skateList.Count}");
                            break;

                        case 7:
                            Console.WriteLine("\nвы выбрали вывод всех элементов");
                            skateList.PrintAll();
                            break;
                        case 8:
                            Console.WriteLine("\nвы выбрали вывод элемента по индексу");
                            Console.Write(" введите индекс элемента: ");
                            if (int.TryParse(Console.ReadLine(), out int printIndex))
                            {
                                skateList.PrintAtIndex(printIndex);
                            }
                            else
                            {
                                Console.WriteLine("ошибка: введите число");
                            }
                            break;
                        case 9:
                            exit = true;
                            Console.WriteLine("\nзавершение работы.");
                            break;

                        default:
                            Console.WriteLine("ошибка: пожалуйста введите число от 1 до 9");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("ошибка: пожалуйста введите число от 1 до 9");
                }
            }

            Console.WriteLine("\nитог:");
            skateList.PrintAll();
        }
    }
}