using System;

namespace RngLab
{
    class Program
    {
        const int TOTAL_ELEMENTS = 10000; // Кількість елементів для генерації
        const int MIN_VAL = 1;            // Нижня межа діапазону
        const int MAX_VAL = 100;          // Верхня межа діапазону
        const int RANGE = MAX_VAL - MIN_VAL + 1; // Розмір діапазону (100)

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=========================================================================");
            Console.WriteLine("  ЛАБОРАТОРНА РОБОТА: ОЦІНКА РІВНОМІРНОСТІ РОЗПОДІЛУ ГПВЧ ");
            Console.WriteLine("=========================================================================");

            bool running = true;
            while (running)
            {
                Console.WriteLine("\nОберіть алгоритм ГПВЧ для тестування:");
                Console.WriteLine("1 — Лінійний конгруентний алгоритм (LGC)");
                Console.WriteLine("2 — Нелінійний конгруентний алгоритм");
                Console.WriteLine("3 — Регістр зсуву з лінійним зворотним зв'язком (LFSR)");
                Console.WriteLine("4 — Вийти з програми");
                Console.Write("\nВаш вибір (1-4): ");

                string choice = Console.ReadLine();
                if (choice == "4")
                {
                    running = false;
                    Console.WriteLine("Програму завершено. Гарного дня!");
                    break;
                }

                int[] generatedNumbers = new int[TOTAL_ELEMENTS];

                // 1. ГЕНЕРАЦІЯ ПОСЛІДОВНОСТІ
                if (choice == "1")
                {
                    generatedNumbers = GenerateLinearCongruential();
                    Console.WriteLine("\n[Успішно] Згенеровано 10 000 чисел лінійним конгруентним методом.");
                }
                else if (choice == "2")
                {
                    generatedNumbers = GenerateNonLinearCongruential();
                    Console.WriteLine("\n[Успішно] Згенеровано 10 000 чисел нелінійним конгруентним методом.");
                }
                else if (choice == "3")
                {
                    generatedNumbers = GenerateLFSR();
                    Console.WriteLine("\n[Успішно] Згенеровано 10 000 чисел за допомогою регістру зсуву (LFSR).");
                }
                else
                {
                    Console.WriteLine("Некоректний вибір, спробуйте ще раз.");
                    continue;
                }

                // 2. ПІДРАХУНОК ЧАСТОТ (індекси від 1 до 100)
                int[] frequencies = new int[MAX_VAL + 1];
                for (int i = 0; i < TOTAL_ELEMENTS; i++)
                {
                    frequencies[generatedNumbers[i]]++;
                }

                // 3. ПОВНИЙ ВИВІД СТАТИСТИКИ ДЛЯ ВСІХ 100 ЧИСЕЛ
                Console.WriteLine("\n--- РЕЗУЛЬТАТИ АНАЛІЗУ РОЗПОДІЛУ (ЧАСТОТИ ПОВТОРЕНЬ) ---");
                Console.WriteLine("При ідеальному розподілі кожне число має з'явитися приблизно 100 разів (10000 / 100).");
                Console.WriteLine("-------------------------------------------------------------------------------------------------");

                // Чесний цикл без пропусків від 1 до 100
                for (int i = 1; i <= MAX_VAL; i++)
                {
                    Console.WriteLine($"Число {i,3} з'явилося: {frequencies[i],4} разів");
                }

                // Контрольна перевірка суми
                int totalSum = 0;
                for (int i = 1; i <= MAX_VAL; i++) totalSum += frequencies[i];
                Console.WriteLine("-------------------------------------------------------------------------------------------------");
                Console.WriteLine($"Загальна сума порахованих частот: {totalSum} (має бути строго 10000)");
            }
        }

        // =========================================================================
        // 1.1 ЛІНІЙНИЙ КОНГРУЕНТНИЙ ГЕНЕРАТОР (X_n+1 = (a * X_n + c) % m)
        // =========================================================================
        static int[] GenerateLinearCongruential()
        {
            int[] result = new int[TOTAL_ELEMENTS];

            long m = 4294967296; // 2^32
            long a = 1664525;
            long c = 1013904223;
            long seed = DateTime.Now.Ticks % m;

            for (int i = 0; i < TOTAL_ELEMENTS; i++)
            {
                seed = (a * seed + c) % m;
                result[i] = (int)(Math.Abs(seed) % RANGE) + MIN_VAL;
            }
            return result;
        }

        // =========================================================================
        // 1.2 НЕЛІНІЙНИЙ КОНГРУЕНТНИЙ ГЕНЕРАТОР (X_n+1 = (d * X_n^2 + a * X_n + c) % m)
        // =========================================================================
        static int[] GenerateNonLinearCongruential()
        {
            int[] result = new int[TOTAL_ELEMENTS];

            long m = 4294967296; // 2^32
            long d = 4096;       // Парний квадратичний коефіцієнт
            long a = 84049;
            long c = 1013904223;
            long seed = DateTime.Now.Ticks % m;

            for (int i = 0; i < TOTAL_ELEMENTS; i++)
            {
                seed = (d * seed * seed + a * seed + c) % m;
                result[i] = (int)(Math.Abs(seed) % RANGE) + MIN_VAL;
            }
            return result;
        }

        // =========================================================================
        // 1.3 РЕГІСТР ЗСУВУ З ЛІНІЙНИМ ЗВОРОТНИМ ЗВ'ЯЗКОМ (LFSR 16-біт)
        // =========================================================================
        static int[] GenerateLFSR()
        {
            int[] result = new int[TOTAL_ELEMENTS];

            ushort lfsr = (ushort)(DateTime.Now.Ticks & 0xFFFF);
            if (lfsr == 0) lfsr = 0xACE1; // Захист від нульового стану

            for (int i = 0; i < TOTAL_ELEMENTS; i++)
            {
                int valueForNumber = 0;
                for (int bit = 0; bit < 8; bit++)
                {
                    // XOR на відповідних тригерах полінома
                    ushort bit_out = (ushort)((lfsr ^ (lfsr >> 2) ^ (lfsr >> 3) ^ (lfsr >> 5)) & 1);
                    lfsr = (ushort)((lfsr >> 1) | (bit_out << 15));

                    valueForNumber = (valueForNumber << 1) | bit_out;
                }

                result[i] = (valueForNumber % RANGE) + MIN_VAL;
            }
            return result;
        }
    }
}