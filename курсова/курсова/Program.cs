using System;
using System.Diagnostics;

namespace курсова
{
    public class Program
    {

        public static string[] Lines = new string[6];
        public static Random rnd = new Random();
        public static int[] array;
        public const string output_file_name = "output.txt";
        public static int[,] arrays;
        public static string[] results = 
        {
            "Швидке сортування: ", "Пірамідальне сортування: ", "Плавне сортування: ", "Інтроспективне сортування: "
        };
        public static int size;

        public static void SetSize(int n)
        {
            size = n;
        }

        public static void ResultsNew()
        {
            results[0] = "Швидке сортування: ";
            results[1] = "Пірамідальне сортування: ";
            results[2] = "Плавне сортування: ";
            results[3] = "Інтроспективне сортування: ";
        }

        public static void GenerateRandomArray(int size)
        {
            
            array = new int[size];
            for (int i = 0; i < size; i++)
                array[i] = rnd.Next(10000);
        }

        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }

        public static QuickSorter QS = new QuickSorter();
        public static HeapSorter HS = new HeapSorter();
        public static SmoothSorter SmSr = new SmoothSorter();
        public static Introsorter IS = new Introsorter();
        public static void SortMenager()
        {
            arrays = new int[4, size];
            if (Form1.QuickSortButton)
            {
                Stopwatch sw = Stopwatch.StartNew();
                QS.SortMetod();
                sw.Stop();
                results[0] += $"{sw.ElapsedMilliseconds}  мс";
            }

            if (Form1.HeapSortButton)
            {
                Stopwatch sw = Stopwatch.StartNew();
                HS.SortMetod();
                sw.Stop();
                results[1] += $"{sw.ElapsedMilliseconds} мс";
            }

            if (Form1.SmoothSortButton)
            {
                Stopwatch sw = Stopwatch.StartNew();
                SmSr.SortMetod();
                sw.Stop();
                results[2] += $"{sw.ElapsedMilliseconds} мс";
            }

            if (Form1.IntroSortButton)
            {
                Stopwatch sw = Stopwatch.StartNew();
                IS.SortMetod();
                sw.Stop();
                results[3] += $"{sw.ElapsedMilliseconds} мс";
            }
        }

        public static void FileManeger()
        {

            Lines[0] = "Початковий масив: ";
            for (int k = 0; k < size; k++)
            {
                Lines[0] += $"{array[k]} ";
            }

            if (Form1.QuickSortButton)
            {
                Lines[1] = "Швидке сортування: ";

                for (int j = 0; j < size; j++)
                {
                    Lines[1] += $"{arrays[0, j]} ";
                }
            }

            if (Form1.HeapSortButton)
            {
                Lines[2] = "Пірамідальне сортування: ";
                for (int j = 0; j < size; j++)
                {
                    Lines[2] += $"{arrays[1, j]} ";
                }
            }

            if (Form1.SmoothSortButton)
            {
                Lines[3] = "Плавне сортування: ";
                for (int j = 0; j < size; j++)
                {
                    Lines[3] += $"{arrays[2, j]} ";
                }
            }

            if (Form1.IntroSortButton)
            {
                Lines[4] = "Інтроспективне сортування: ";
                for (int j = 0; j < size; j++)
                {
                    Lines[4] += $"{arrays[3, j]} ";
                }
            }

            File.WriteAllLines(output_file_name, Lines);


            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = output_file_name,
                UseShellExecute = true
            };

            Process.Start(psi);

            Array.Clear(Lines);
            Array.Clear(results);
            Array.Clear(array);
            Array.Clear(arrays);
            ResultsNew();
        }
    }
} 