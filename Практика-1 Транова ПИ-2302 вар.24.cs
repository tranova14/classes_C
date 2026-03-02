using System;

// Базовый класс Магазин
class Store
{
    public string Street { get; set; }
    public int HouseNumber { get; set; }

    // Конструктор класса Магазин
    public Store(string street, int houseNumber) 
    {
        Street = street;
        HouseNumber = houseNumber; 
    }
    
    public virtual double CalculateStoreArea()
    {
        return 0; 
    }
}

// Класс Строительный магазин (потомок Магазин)
class HardwareStore : Store 
{
    public double StoreAreaValue { get; set; } // площадь магазина
    public int NumberOfProducts { get; set; } // количество товаров

// Конструктор класса строительный магазин

    public HardwareStore(string street, int houseNumber, double area, int numberOfProducts) 
        : base(street, houseNumber)
    {
        StoreAreaValue = area;
        NumberOfProducts = numberOfProducts;
    }

    public override double CalculateStoreArea()
    {
        return StoreAreaValue;
    }
}

// Класс Супермаркет (потомок Магазин)
class Hypermarket : Store
{
    public int NumberOfProductTypes { get; set; } // количество видов товаров
    public int[] ProductsCountPerType { get; set; } // количество товаров каждого вида

// Конструктор класса Супермаркет

    public Hypermarket(string street, int houseNumber, int numberOfTypes, int[] productsCount) 
        : base(street, houseNumber)
    {
        NumberOfProductTypes = numberOfTypes;
        ProductsCountPerType = productsCount;
    }

    public override double CalculateStoreArea()
    {
        if (ProductsCountPerType == null)
            return 0;
            
        double totalProductsCount = 0;
        foreach (int count in ProductsCountPerType)
        {
            totalProductsCount += count;
        }
        return totalProductsCount * 1;
    }
}

// Тестирование 
class Program
{
    static void Main()
    {
        Console.WriteLine("Тестирование классов");

        // Создаем массив магазинов
        Store[] stores = new Store[2];
        
        // Создаем объекты разных типов
        stores[0] = new HardwareStore("Ленина", 10, 150.5, 75);
        stores[1] = new Hypermarket("Садовая", 5, 3, new int[] {100, 200, 50});
        
        
        stores[0].Street = "Звездная"; // set
        Console.WriteLine($"Изменненная улица: {stores[0].Street}"); // get

        // Переменные для подсчета товаров
        int totalNumberOfProducts = 0;
        int productsInHardwareStores = 0;
        int productsInHypermarkets = 0;

        // Перебираем все магазины в массиве
        for (int i = 0; i < stores.Length; i++)
        {
            Console.WriteLine($"\nStore {i + 1}");
            Console.WriteLine($"Улица: {stores[i].Street}, Дом: {stores[i].HouseNumber}");

            if (stores[i] is HardwareStore hardwareStore)
            {
                Console.WriteLine("Вид: строительный магазин");
                productsInHardwareStores += hardwareStore.NumberOfProducts;
            }
            else if (stores[i] is Hypermarket hypermarket)
            {
                Console.WriteLine("Тип: гипермаркет");
                Console.WriteLine($"Количество видов продуктов: {hypermarket.NumberOfProductTypes}");
                
                int productsInHypermarket = 0;
                for (int j = 0; j < hypermarket.ProductsCountPerType.Length; j++)
                {
                    productsInHypermarket += hypermarket.ProductsCountPerType[j];
                    Console.WriteLine($"Продуктов вида {j + 1}: {hypermarket.ProductsCountPerType[j]}");
                }
                
                productsInHypermarkets += productsInHypermarket;
                Console.WriteLine($"Всего продуктов  в супермаркете: {productsInHypermarket}");
            }

            double area = stores[i].CalculateStoreArea();
            Console.WriteLine($"Площадь магазина: {area} sq.m");
        }

        // Вычисляем общее количество товаров
        totalNumberOfProducts = productsInHardwareStores + productsInHypermarkets;

        // Выводим итоговую статистику
        Console.WriteLine("\nSummary");
        Console.WriteLine($"Всего товаров: {totalNumberOfProducts}");
        Console.WriteLine($"Товаров в строительном магазине: {productsInHardwareStores}");
        Console.WriteLine($"Товаров в гипермаркете: {productsInHypermarkets}");
    }
}