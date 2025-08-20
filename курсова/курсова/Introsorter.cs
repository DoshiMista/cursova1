using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace курсова
{
    public class Introsorter : SortMetodClass
    {
        override public void SortMetod()
        {
            arr = new int[Program.size];
            arr = (int[])Program.array.Clone();
            comparisons = 0;
            int depthLimit = 2 * (int)Math.Log(arr.Length, 2);
            IntrosortRecursive(0, arr.Length - 1, depthLimit);
            Program.results[3] += $"{comparisons} порівнянь, {switches} перестановок, ";
            comparisons = 0;
            switches = 0;
            for (int i = 0; i < Program.size; i++)
            {
                Program.arrays[3, i] = arr[i];
            }
        }

        private void IntrosortRecursive(int start, int end, int depthLimit)
        {
            int size = end - start + 1;
            comparisons++;
            if (size <= 16)
            {
                InsertionSort(start, end);
                return;
            }
            comparisons++;
            if (depthLimit == 0)
            {
                HeapSortRange(start, end);
                return;
            }

            int pivot = arr[start + size / 2];
            int index = Partition(start, end, pivot);
            IntrosortRecursive(start, index - 1, depthLimit - 1);
            IntrosortRecursive(index, end, depthLimit - 1);
        }

        private int Partition(int left, int right, int pivot)
        {
            while (left <= right)
            {
                while (arr[left] < pivot) left++;
                while (arr[right] > pivot) right--;
                if (left <= right)
                {
                    (arr[left], arr[right]) = (arr[right], arr[left]);
                    switches++;
                    left++;
                    right--;
                }
                comparisons++;
            }
            return left;
        }

        private int InsertionSort(int start, int end)
        {
            for (int i = start + 1; i <= end; i++)
            {
                int key = arr[i];
                int j = i - 1;
                while (j >= start && arr[j] > key)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = key;
            }
            return comparisons;
        }

        private void HeapSortRange(int start, int end)
        {
            int size = end - start + 1;
            for (int i = size / 2 - 1; i >= 0; i--)
                HeapifyRange(start, size, i);
            for (int i = size - 1; i > 0; i--)
            {
                (arr[start], arr[start + i]) = (arr[start + i], arr[start]);
                switches++;
                HeapifyRange(start, i, 0);
            }
        }

        private void HeapifyRange(int start, int size, int i)
        {
            int largest = i;
            int l = 2 * i + 1;
            int r = 2 * i + 2;

            if (l < size && arr[start + l] > arr[start + largest]) largest = l;
            if (r < size && arr[start + r] > arr[start + largest]) largest = r;
            comparisons += 2;
            if (largest != i)
            {
                comparisons++;
                (arr[start + i], arr[start + largest]) = (arr[start + largest], arr[start + i]);
                switches++;
                HeapifyRange(start, size, largest);
            }
        }
    }
}

