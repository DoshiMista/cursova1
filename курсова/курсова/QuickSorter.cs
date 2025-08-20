using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace курсова
{
    public class QuickSorter : SortMetodClass
    {
        override public void SortMetod()
        {
            comparisons = 0;
            arr = new int[Program.size];
            arr = (int[])Program.array.Clone();
            QuickSort(0, arr.Length - 1);
            Program.results[0] += $"{comparisons} порівнянь, {switches} перестановок, ";
            comparisons = 0;
            switches = 0;
            for (int i = 0; i < Program.size; i++)
            {
                Program.arrays[0,i] = arr[i];
            }
        }
        
        private void QuickSort(int left, int right)
        {
            if (left >= right) return;
            int pivot = arr[(left + right) / 2];
            int index = Partition(left, right, pivot);
            QuickSort(left, index - 1);
            QuickSort(index, right);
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
    }
}
