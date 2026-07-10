using System;
using System.Linq;
using System.Collections.Generic;

namespace Algorithms
{
    class Program
    {
        static void Main()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Wybierz algorytm\n");
                Console.WriteLine(
                    "1. Problem plecakowy\n" +
                    "2. Problem komiwojażera\n" +
                    "3. Particle Swarm Optimization\n" +
                    "4. Exit");

                string input = Console.ReadLine();

                if (!int.TryParse(input, out int x))
                {
                    Console.WriteLine("Nieprawidłowy wybór. Naciśnij Enter by kontynuować.");
                    Console.ReadKey();
                    continue;
                }

                switch (x)
                {
                    case 1:
                        UruchomProblemPlecakowy();
                        break;

                    case 2:
                        UruchomProblemKomiwojazera();
                        break;

                    case 3:
                        UruchomPSO();
                        break;

                    case 4:
                        Environment.Exit(0);
                        break;

                    default:
                        Console.WriteLine("Nieprawidłowy wybór. Naciśnij Enter by kontynuować.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // ==================== PROBLEM PLECAKOWY ====================
        static void UruchomProblemPlecakowy()
        {
            Console.WriteLine("=== PROBLEM PLECAKOWY ===\n");

            Console.Write("Podaj liczbę przedmiotów: ");
            int n = int.Parse(Console.ReadLine());

            int[] wartosci = new int[n];
            int[] wagi = new int[n];

            Console.WriteLine("\nPodaj wartości przedmiotów:");
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Wartość przedmiotu {i + 1}: ");
                wartosci[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("\nPodaj wagi przedmiotów:");
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Waga przedmiotu {i + 1}: ");
                wagi[i] = int.Parse(Console.ReadLine());
            }

            Console.Write("\nPodaj pojemność plecaka: ");
            int pojemnosc = int.Parse(Console.ReadLine());

            int maksymalnaWartosc = ProblemPlecakowy(wartosci, wagi, pojemnosc);

            Console.WriteLine($"\nMaksymalna wartość, jaką można zmieścić w plecaku: {maksymalnaWartosc}");
            Console.WriteLine("\nNaciśnij Enter, aby wrócić do menu...");
            Console.ReadKey();
        }

        static int ProblemPlecakowy(int[] val, int[] wt, int W)
        {
            int n = val.Length;
            int[,] dp = new int[n + 1, W + 1];

            for (int i = 0; i <= n; i++)
            {
                for (int w = 0; w <= W; w++)
                {
                    if (i == 0 || w == 0)
                        dp[i, w] = 0;
                    else if (wt[i - 1] <= w)
                        dp[i, w] = Math.Max(val[i - 1] + dp[i - 1, w - wt[i - 1]], dp[i - 1, w]);
                    else
                        dp[i, w] = dp[i - 1, w];
                }
            }
            return dp[n, W];
        }

        // ==================== PROBLEM KOMIWOJAŻERA ====================
        static void UruchomProblemKomiwojazera()
        {
            Console.WriteLine("=== PROBLEM KOMIWOJAŻERA ===\n");

            Console.Write("Podaj liczbę miast (możliwa liczba 2-18): ");
            int n = int.Parse(Console.ReadLine());

            int[,] odleglosc = new int[n, n];

            Console.WriteLine("\nPodaj macierz odległości:");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (i == j)
                    {
                        odleglosc[i, j] = 0;
                        continue;
                    }
                    Console.Write($"Odległość {i} → {j}: ");
                    odleglosc[i, j] = int.Parse(Console.ReadLine());
                }
            }

            var wynik = ProblemKomiwojazera(odleglosc, n);

            Console.WriteLine($"\nNajkrótsza trasa ma długość: {wynik.distance}");
            Console.WriteLine($"Kolejność odwiedzin miast: {string.Join(" -> ", wynik.path)}");

            Console.WriteLine("\nNaciśnij Enter, aby wrócić do menu...");
            Console.ReadKey();
        }

        static (int distance, int[] path) ProblemKomiwojazera(int[,] dist, int n)
        {
            if (n < 2 || n > 18)
            {
                Console.WriteLine("BŁĄD: Liczba miast musi być od 2 do 18.");
                return (-1, new int[0]);
            }

            int size = 1 << n;
            int[,] dp = new int[size, n];
            int[,] parent = new int[size, n];

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    parent[i, j] = -1;
                }
            }
            const int INF = int.MaxValue / 2;

            for (int i = 0; i < size; i++)
                for (int j = 0; j < n; j++)
                    dp[i, j] = INF;

            dp[1, 0] = 0;

            for (int mask = 0; mask < size; mask++)
            {
                for (int u = 0; u < n; u++)
                {
                    if (dp[mask, u] == INF) continue;

                    for (int v = 0; v < n; v++)
                    {
                        if ((mask & (1 << v)) != 0) continue;

                        int newMask = mask | (1 << v);
                        int newCost = dp[mask, u] + dist[u, v];

                        if (newCost < dp[newMask, v])
                        {
                            dp[newMask, v] = newCost;
                            parent[newMask, v] = u;
                        }
                    }
                }
            }

            int fullMask = (1 << n) - 1;
            int minDist = INF;
            int lastCity = -1;

            for (int i = 1; i < n; i++)
            {
                if (dp[fullMask, i] != INF)
                {
                    int total = dp[fullMask, i] + dist[i, 0];
                    if (total < minDist)
                    {
                        minDist = total;
                        lastCity = i;
                    }
                }
            }

            if (lastCity == -1)
                return (-1, new int[0]);

            List<int> pathList = new List<int>();
            int currentMask = fullMask;
            int current = lastCity;

            while (current != -1)
            {
                pathList.Add(current);

                int prev = parent[currentMask, current];

                currentMask = currentMask ^ (1 << current);
                current = prev;
            }

            pathList.Reverse();
            pathList.Add(0);

            return (minDist, pathList.ToArray());
        }

        // ==================== PARTICLE SWARM OPTIMIZATION ====================
        static void UruchomPSO()
        {
            Console.WriteLine("=== PARTICLE SWARM OPTIMIZATION ===\n");

            Console.Write("Podaj wymiar problemu (liczba zmiennych): ");
            int wymiar = int.Parse(Console.ReadLine());

            Console.Write("Podaj liczbę cząstek: ");
            int liczbaCzastek = int.Parse(Console.ReadLine());

            Console.Write("Podaj liczbę iteracji: ");
            int iteracje = int.Parse(Console.ReadLine());

            Console.Write("Podaj dolną granicę zakresu: ");
            double min = double.Parse(Console.ReadLine());

            Console.Write("Podaj górną granicę zakresu: ");
            double max = double.Parse(Console.ReadLine());

            // Funkcja celu
            Func<double[], double> funkcjaCelu = x =>
            {
                double suma = 0;
                for (int i = 0; i < x.Length; i++)
                    suma += x[i] * x[i];
                return suma;
            };

            var wynik = ParticleSwarmOptimization(funkcjaCelu, wymiar, liczbaCzastek, iteracje, min, max);

            Console.WriteLine($"\nNajlepsze znalezione rozwiązanie:");
            Console.WriteLine($"Wartość funkcji celu: {wynik.bestFitness:F6}");
            Console.Write("Pozycja: [");
            Console.Write(string.Join(", ", wynik.bestPosition.Select(p => p.ToString("F4"))));
            Console.WriteLine("]");

            Console.WriteLine("\nNaciśnij Enter, aby wrócić do menu...");
            Console.ReadKey();
        }

        static (double[] bestPosition, double bestFitness) ParticleSwarmOptimization(
        Func<double[], double> funkcjaCelu,
        int wymiar,
        int liczbaCzastek,
        int iteracje,
        double minBound,
        double maxBound)
        {
            Random rand = new Random();
            const double wMax = 0.9;      // początkowa inertia
            const double wMin = 0.4;      // końcowa inertia
            const double c1 = 1.5;        // cognitive
            const double c2 = 1.5;        // social
            double vmax = (maxBound - minBound) * 0.2; // ograniczenie prędkości

            // Struktury danych
            double[,] pozycje = new double[liczbaCzastek, wymiar];
            double[,] predkosci = new double[liczbaCzastek, wymiar];
            double[,] najlepszePozycje = new double[liczbaCzastek, wymiar];
            double[] najlepszeFitness = new double[liczbaCzastek];

            double[] globalneNajlepsze = new double[wymiar];
            double globalneNajlepszeFitness = double.MaxValue;

            // Inicjalizacja
            for (int i = 0; i < liczbaCzastek; i++)
            {
                for (int j = 0; j < wymiar; j++)
                {
                    pozycje[i, j] = minBound + rand.NextDouble() * (maxBound - minBound);
                    predkosci[i, j] = (rand.NextDouble() - 0.5) * (maxBound - minBound) * 0.1;

                    najlepszePozycje[i, j] = pozycje[i, j];
                }

                najlepszeFitness[i] = funkcjaCelu(GetRow(pozycje, i));

                if (najlepszeFitness[i] < globalneNajlepszeFitness)
                {
                    globalneNajlepszeFitness = najlepszeFitness[i];
                    CopyRow(pozycje, i, globalneNajlepsze);
                }
            }

            // Główna pętla
            for (int iter = 0; iter < iteracje; iter++)
            {
                double w;

                if (iteracje == 1)
                {
                    w = wMax;
                }
                else
                {
                    w = wMax - (wMax - wMin) * iter / (iteracje - 1);
                }

                for (int i = 0; i < liczbaCzastek; i++)
                {
                    double[] currentPos = GetRow(pozycje, i);

                    for (int j = 0; j < wymiar; j++)
                    {
                        double r1 = rand.NextDouble();
                        double r2 = rand.NextDouble();

                        predkosci[i, j] = w * predkosci[i, j] +
                                          c1 * r1 * (najlepszePozycje[i, j] - pozycje[i, j]) +
                                          c2 * r2 * (globalneNajlepsze[j] - pozycje[i, j]);

                        if (predkosci[i, j] > vmax) predkosci[i, j] = vmax;
                        if (predkosci[i, j] < -vmax) predkosci[i, j] = -vmax;

                        pozycje[i, j] += predkosci[i, j];

                        if (pozycje[i, j] < minBound)
                        {
                            pozycje[i, j] = minBound;
                            predkosci[i, j] = -predkosci[i, j] * 0.5;
                        }
                        if (pozycje[i, j] > maxBound)
                        {
                            pozycje[i, j] = maxBound;
                            predkosci[i, j] = -predkosci[i, j] * 0.5;
                        }
                    }

                    double currentFitness = funkcjaCelu(GetRow(pozycje, i));

                    if (currentFitness < najlepszeFitness[i])
                    {
                        CopyRow(pozycje, i, najlepszePozycje, i);
                        najlepszeFitness[i] = currentFitness;

                        if (currentFitness < globalneNajlepszeFitness)
                        {
                            globalneNajlepszeFitness = currentFitness;
                            CopyRow(pozycje, i, globalneNajlepsze);
                        }
                    }
                }
            }

            return (globalneNajlepsze, globalneNajlepszeFitness);
        }

        // Pomocnicze metody do obsługi 2D array jako wektorów
        static double[] GetRow(double[,] array, int row)
        {
            int cols = array.GetLength(1);
            double[] result = new double[cols];
            for (int j = 0; j < cols; j++) result[j] = array[row, j];
            return result;
        }

        static void CopyRow(double[,] source, int srcRow, double[] destination)
        {
            for (int j = 0; j < destination.Length; j++)
                destination[j] = source[srcRow, j];
        }

        static void CopyRow(double[,] source, int srcRow, double[,] dest, int destRow)
        {
            int cols = source.GetLength(1);
            for (int j = 0; j < cols; j++)
                dest[destRow, j] = source[srcRow, j];
        }
    }
}