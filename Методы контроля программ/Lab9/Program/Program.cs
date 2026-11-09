using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

class Program {
    static void Main(string[] args) {
        // --- проверка аргументов ---
        if (args.Length < 1 || args.Length > 2) {
            Console.WriteLine("Использование: SortLab.exe <файл> [quick|bubble]");
            Console.WriteLine("Пример:       SortLab.exe data_2kb.txt bubble");
            return;
        }

        string file = args[0];
        string algo = args.Length > 1 ? args[1].ToLower() : "bubble";

        if (algo != "quick" && algo != "bubble") {
            Console.WriteLine($"Неизвестный алгоритм: '{algo}'. Допустимо: quick, bubble.");
            return;
        }

        if (!File.Exists(file)) {
            Console.WriteLine($"Файл не найден: {Path.GetFullPath(file)}");
            return;
        }

        // --- загрузка с проверкой данных ---
        int[] arr;
        try {
            arr = File.ReadAllLines(file).Where(l => !string.IsNullOrWhiteSpace(l)).Select(int.Parse).ToArray();
        }
        catch (FormatException) {
            Console.WriteLine("Ошибка: в файле есть строки, не являющиеся целыми числами.");
            return;
        }
        catch (Exception ex) {
            Console.WriteLine($"Ошибка чтения файла: {ex.Message}");
            return;
        }

        if (arr.Length == 0) {
            Console.WriteLine("Файл пуст или не содержит чисел.");
            return;
        }

        Console.WriteLine($"{arr.Length} элементов, алгоритм: {algo}");

        var sw = Stopwatch.StartNew();

        if (algo == "quick") QuickSort(arr, 0, arr.Length - 1);
        else BubbleSort(arr);

        sw.Stop();
        Console.WriteLine($"Время: {sw.ElapsedMilliseconds} мс");
        Console.WriteLine("Готово. Жми Enter для выхода.");
        Console.ReadLine(); // чтобы dotTrace успел снять снапшот
    }

    static void QuickSort(int[] a, int l, int r) {
        if (l >= r) return;
        int p = a[(l + r) / 2], i = l, j = r;
        while (i <= j) {
            while (a[i] < p) i++;
            while (a[j] > p) j--;
            if (i <= j) { (a[i], a[j]) = (a[j], a[i]); i++; j--; }
        }
        QuickSort(a, l, j);
        QuickSort(a, i, r);
    }

    static void BubbleSort(int[] a) {
        for (int i = 0; i < a.Length - 1; i++)
            for (int j = 0; j < a.Length - i - 1; j++)
                if (a[j] > a[j + 1])
                    (a[j], a[j + 1]) = (a[j + 1], a[j]);
    }
}