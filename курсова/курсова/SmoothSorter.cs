using System;
using System.Collections.Generic;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace курсова
{
    public class SmoothSorter : SortMetodClass
    {
        private static readonly List<int> leonardo = new List<int> { 1, 1 };

        private static int LeonardoNumber(int k)
        {
            while (leonardo.Count <= k)
            {
                int next = leonardo[leonardo.Count - 1] + leonardo[leonardo.Count - 2] + 1;
                leonardo.Add(next);
            }
            return leonardo[k];
        }

        private void Swap(int i, int j)
        {
            (arr[i], arr[j]) = (arr[j], arr[i]);
            switches++;
        }

        private void Heapify(int root, int size)
        {
            int largest = root;
            int left = 2 * root + 1;
            int right = 2 * root + 2;

            if (left < size && arr[left] > arr[largest])
                largest = left;


            if (right < size && arr[right] > arr[largest])
                largest = right;

            comparisons += 2;

            if (largest != root)
            {
                comparisons++;
                Swap(root, largest);
                Heapify(largest, size);
            }
        }

        public void SortMetod()
        {
            arr = new int[Program.size];
            arr = (int[])Program.array.Clone();
            comparisons = 0;
            int n = arr.Length;

            for (int i = n / 2 - 1; i >= 0; i--)
                Heapify(i, n);

            for (int i = n - 1; i > 0; i--)
            {
                Swap(0, i);
                Heapify(0, i);
            }
            Program.results[2] += $"{comparisons} порівнянь, {switches} перестановок, ";
            comparisons = 0;
            switches = 0;
            for (int i = 0; i < Program.size; i++)
            {
                Program.arrays[2, i] = arr[i];
            }
        }
    }
}
