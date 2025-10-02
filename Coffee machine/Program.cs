using System;

class Program
{
    static void Main()
    {
        // Константы для напитков
        const int AmericanoWater = 300;
        const int AmericanoPrice = 150;
        const int LatteWater = 30;
        const int LatteMilk = 270;
        const int LattePrice = 170;
        
        // Ввод начальных ингредиентов
        Console.Write("Введите количество воды в мл: ");
        int water = int.Parse(Console.ReadLine());
        
        Console.Write("Введите количество молока в мл: ");
        int milk = int.Parse(Console.ReadLine());
        
        // Счетчики
        int americanoCount = 0;
        int latteCount = 0;
        int totalEarnings = 0;
        
        // Основной цикл обслуживания
        while (true)
        {
            // Проверяем, можно ли приготовить хотя бы один напиток
            bool canMakeAmericano = water >= AmericanoWater;
            bool canMakeLatte = water >= LatteWater && milk >= LatteMilk;
            
            if (!canMakeAmericano && !canMakeLatte)
            {
                // Ингредиенты закончились - выводим отчет и завершаем
                Console.WriteLine("\n*Отчёт*");
                Console.WriteLine("Ингредиенты подошли к концу");
                Console.WriteLine("Остаток воды: " + water + " мл");
                Console.WriteLine("Остаток молока: " + milk + " мл");
                Console.WriteLine("Кружек американо приготовлено: " + americanoCount);
                Console.WriteLine("Кружек латте приготовлено: " + latteCount);
                Console.WriteLine("Итого: " + totalEarnings + " рублей.");
                break;
            }
            
            // Запрос выбора напитка
            Console.Write("\nВыберите напиток (1 — американо, 2 — латте): ");
            int choice = int.Parse(Console.ReadLine());
            
            if (choice == 1) // Американо
            {
                if (water >= AmericanoWater)
                {
                    water -= AmericanoWater;
                    americanoCount++;
                    totalEarnings += AmericanoPrice;
                    Console.WriteLine("Ваш напиток готов.");
                }
                else
                {
                    Console.WriteLine("Не хватает воды.");
                }
            }
            else if (choice == 2) // Латте
            {
                if (water >= LatteWater && milk >= LatteMilk)
                {
                    water -= LatteWater;
                    milk -= LatteMilk;
                    latteCount++;
                    totalEarnings += LattePrice;
                    Console.WriteLine("Ваш напиток готов.");
                }
                else if (water < LatteWater)
                {
                    Console.WriteLine("Не хватает воды.");
                }
                else
                {
                    Console.WriteLine("Не хватает молока.");
                }
            }
            else
            {
                Console.WriteLine("Неверный выбор. Выберите 1 или 2.");
            }
            
            // Показываем текущие остатки после каждого заказа
            Console.WriteLine($"Остаток: вода {water} мл, молоко {milk} мл");
        }
    }
}