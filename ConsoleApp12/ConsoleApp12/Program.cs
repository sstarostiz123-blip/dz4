using System;
using System.Text;
using System.Collections.Generic;
using System.Linq;

namespace dz
{
    public class Product
    {
        private string _tovar;
        private double _price;
        private int _count;
        private double _discount; 

        
        public Product()
        {
            _tovar = "Неизвестно";
            _price = 0;
            _count = 0;
            _discount = 0;
        }


        public Product(string tovar, double price, int count, double discount = 0)
        {
            _tovar = tovar;
            Price = price;
            Count = count;
            Discount = discount; 
        }

     
        public string Tovar
        {
            get { return _tovar; }
            set { _tovar = value ?? "Неизвестно"; }
        }

     
        public double Price
        {
            get { return _price; }
            set
            {
                if (value >= 0)
                    _price = value;
                else
                {
                    _price = 0;
                    Console.WriteLine("Предупреждение: Цена не может быть отрицательной. Установлено значение 0.");
                }
            }
        }


        public int Count
        {
            get { return _count; }
            set
            {
                if (value >= 0)
                    _count = value;
                else
                {
                    _count = 0;
                    Console.WriteLine("Предупреждение: Количество не может быть отрицательным. Установлено значение 0.");
                }
            }
        }


        public double Discount
        {
            get { return _discount; }
            set
            {
                if (value >= 0 && value <= 100)
                    _discount = value;
                else
                {
                    _discount = 0;
                    Console.WriteLine("Предупреждение: Скидка должна быть от 0 до 100%. Установлено значение 0.");
                }
            }
        }

      
        public static bool operator >(Product p1, Product p2)
        {
            return p1.Price > p2.Price;
        }

        public static bool operator <(Product p1, Product p2)
        {
            return p1.Price < p2.Price;
        }

   
        public void Print()
        {
            Console.WriteLine($"Наименование: {Tovar}");
            Console.WriteLine($"Цена: {Price:F2} руб.");
            Console.WriteLine($"Количество на складе: {Count} шт.");
            Console.WriteLine($"Скидка: {Discount:F1}%");
            Console.WriteLine($"Общая стоимость: {GetTotalValue():F2} руб.");
            if (Discount > 0)
            {
                Console.WriteLine($"Стоимость со скидкой: {GetTotalValueWithDiscount():F2} руб.");
            }
            Console.WriteLine(new string('-', 40));
        }

        public double GetTotalValue()
        {
            return Price * Count;
        }

   
        public double GetTotalValue(double personalDiscount)
        {

            if (personalDiscount < 0) personalDiscount = 0;
            if (personalDiscount > 100) personalDiscount = 100;

            double total = Price * Count;
            return total * (1 - personalDiscount / 100);
        }

        public double GetTotalValueWithDiscount()
        {
            double total = Price * Count;
            return total * (1 - _discount / 100);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            List<Product> products = new List<Product>();
            bool continueInput = true;

            Console.WriteLine("=== Программа учета товаров ===\n");


            Console.WriteLine("Создаем тестовые товары:\n");

            Product product1 = new Product("Ручка шариковая", 50.50, 100, 5);
            Product product2 = new Product("Карандаш простой", 30.75, 200, 0);
            Product product3 = new Product("Линейка 30 см", 80.25, 50, 10);
            Product product4 = new Product("Тетрадь 48 листов", 120.00, 150, 15);

            products.Add(product1);
            products.Add(product2);
            products.Add(product3);
            products.Add(product4);

   
            Console.WriteLine("Информация о тестовых товарах:");
            foreach (var product in products)
            {
                product.Print();
            }

            Product mostExpensive = products[0];
            for (int i = 1; i < products.Count; i++)
            {
                if (products[i] > mostExpensive)
                {
                    mostExpensive = products[i];
                }
            }

            Console.WriteLine($"\nСАМЫЙ ДОРОГОЙ ТОВАР: {mostExpensive.Tovar} (Цена: {mostExpensive.Price:F2} руб.)\n");

            Console.WriteLine("Демонстрация расчета стоимости со скидкой:");
            foreach (var product in products)
            {
                Console.WriteLine($"\nТовар: {product.Tovar}");
                Console.WriteLine($"  Обычная стоимость: {product.GetTotalValue():F2} руб.");
                Console.WriteLine($"  Со скидкой товара ({product.Discount}%): {product.GetTotalValueWithDiscount():F2} руб.");

            
                double personalDiscount = 20;
                Console.WriteLine($"  С персональной скидкой ({personalDiscount}%): {product.GetTotalValue(personalDiscount):F2} руб.");
            }

            Console.WriteLine("\n" + new string('=', 60));
            Console.WriteLine("ТЕПЕРЬ ВЫ МОЖЕТЕ ДОБАВИТЬ СВОИ ТОВАРЫ");
            Console.WriteLine(new string('=', 60) + "\n");

            while (continueInput)
            {
                Console.WriteLine("Введите информацию о новом товаре:");

                string name = "";
                bool validName = false;

                while (!validName)
                {
                    Console.Write("Название товара (только буквы): ");
                    name = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Console.WriteLine("Ошибка! Название не может быть пустым.");
                        continue;
                    }

                    if (name.Any(char.IsDigit))
                    {
                        Console.WriteLine("Ошибка! Название товара не должно содержать цифры.");
                        continue;
                    }

                    if (name.All(c => char.IsLetter(c) || char.IsWhiteSpace(c) || c == '-'))
                    {
                        validName = true;
                    }
                    else
                    {
                        Console.WriteLine("Ошибка! Название должно содержать только буквы, пробелы и дефисы.");
                    }
                }

                double price = 0;
                bool validPrice = false;
                while (!validPrice)
                {
                    Console.Write("Цена за единицу (руб.): ");
                    string priceInput = Console.ReadLine();

                    if (priceInput.Any(char.IsLetter))
                    {
                        Console.WriteLine("Ошибка! Цена не должна содержать буквы.");
                        continue;
                    }

                    priceInput = priceInput.Replace('.', ',');

                    if (double.TryParse(priceInput, out price))
                    {
                        if (price >= 0)
                        {
                            validPrice = true;
                        }
                        else
                        {
                            Console.WriteLine("Ошибка! Цена не может быть отрицательной.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Ошибка! Введите корректное число для цены.");
                    }
                }

                int count = 0;
                bool validCount = false;
                while (!validCount)
                {
                    Console.Write("Количество на складе (шт.): ");
                    string countInput = Console.ReadLine();

                    if (countInput.Any(char.IsLetter))
                    {
                        Console.WriteLine("Ошибка! Количество не должно содержать буквы.");
                        continue;
                    }

                    if (int.TryParse(countInput, out count))
                    {
                        if (count >= 0)
                        {
                            validCount = true;
                        }
                        else
                        {
                            Console.WriteLine("Ошибка! Количество не может быть отрицательным.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Ошибка! Введите целое число для количества.");
                    }
                }

     
                double discount = 0;
                bool validDiscount = false;
                while (!validDiscount)
                {
                    Console.Write("Скидка (0-100%): ");
                    string discountInput = Console.ReadLine();

                    if (discountInput.Any(char.IsLetter))
                    {
                        Console.WriteLine("Ошибка! Скидка не должна содержать буквы.");
                        continue;
                    }

                    discountInput = discountInput.Replace('.', ',');

                    if (double.TryParse(discountInput, out discount))
                    {
                        if (discount >= 0 && discount <= 100)
                        {
                            validDiscount = true;
                        }
                        else
                        {
                            Console.WriteLine("Ошибка! Скидка должна быть от 0 до 100.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Ошибка! Введите корректное число для скидки.");
                    }
                }

   
                Product newProduct = new Product(name, price, count, discount);
                products.Add(newProduct);

                Console.WriteLine("\n✓ Товар успешно добавлен!\n");

         
                bool validAnswer = false;
                while (!validAnswer)
                {
                    Console.Write("Хотите добавить еще один товар? (да/нет): ");
                    string answer = Console.ReadLine().Trim().ToLower();

                    if (answer == "да" || answer == "д" || answer == "yes" || answer == "y")
                    {
                        continueInput = true;
                        validAnswer = true;
                        Console.WriteLine();
                    }
                    else if (answer == "нет" || answer == "н" || answer == "no" || answer == "n")
                    {
                        continueInput = false;
                        validAnswer = true;
                    }
                    else
                    {
                        Console.WriteLine("Ошибка! Пожалуйста, введите 'да' или 'нет'.");
                    }
                }
            }

            Console.WriteLine("\n" + new string('=', 60));
            Console.WriteLine("ИТОГОВЫЙ СПИСОК ВСЕХ ТОВАРОВ");
            Console.WriteLine(new string('=', 60) + "\n");

            double totalSum = 0;
            double totalSumWithDiscount = 0;

            for (int i = 0; i < products.Count; i++)
            {
                Console.WriteLine($"Товар #{i + 1}:");
                products[i].Print();
                totalSum += products[i].GetTotalValue();
                totalSumWithDiscount += products[i].GetTotalValueWithDiscount();
            }

            Console.WriteLine($"ОБЩАЯ СТОИМОСТЬ ВСЕХ ТОВАРОВ: {totalSum:F2} руб.");
            Console.WriteLine($"ОБЩАЯ СТОИМОСТЬ СО СКИДКАМИ: {totalSumWithDiscount:F2} руб.");

       
            mostExpensive = products[0];
            for (int i = 1; i < products.Count; i++)
            {
                if (products[i] > mostExpensive)
                {
                    mostExpensive = products[i];
                }
            }

            Console.WriteLine($"\nСАМЫЙ ДОРОГОЙ ТОВАР СРЕДИ ВСЕХ: {mostExpensive.Tovar} (Цена: {mostExpensive.Price:F2} руб.)");

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}