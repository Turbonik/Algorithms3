using System;
using System.Collections.Generic;

namespace Algorithms3
{
    public static class Sorting
    {
 
        public static void SelectionSort(int[] arr)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < n; j++)
                    if (arr[j] < arr[minIndex])
                        minIndex = j;

                (arr[i], arr[minIndex]) = (arr[minIndex], arr[i]);
            }
        }
 
        public static void InsertionSort(int[] arr)
        {
            for (int i = 1; i < arr.Length; i++)
            {
                int key = arr[i];
                int j = i - 1;

                while (j >= 0 && arr[j] > key)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = key;
            }
        }
 
        public static void QuickSort(int[] arr)
        {
            QuickSortRecursive(arr, 0, arr.Length - 1);
        }

        private static void QuickSortRecursive(int[] arr, int left, int right)
        {
            if (left >= right) return;

            int pivot = arr[(left + right) / 2];
            int index = Partition(arr, left, right, pivot);

            QuickSortRecursive(arr, left, index - 1);
            QuickSortRecursive(arr, index, right);
        }

        private static int Partition(int[] arr, int left, int right, int pivot)
        {
            while (left <= right)
            {
                while (arr[left] < pivot) left++;
                while (arr[right] > pivot) right--;

                if (left <= right)
                {
                    (arr[left], arr[right]) = (arr[right], arr[left]);
                    left++;
                    right--;
                }
            }
            return left;
        }
 

        private static int Left(int i) => 2 * i + 1;
        private static int Right(int i) => 2 * i + 2;

        public static void HeapSort(int[] arr)
        {
            int n = arr.Length;
 
            for (int i = n / 2 - 1; i >= 0; i--)
                Heapify(arr, n, i);
 
            for (int i = n - 1; i > 0; i--)
            {
                (arr[0], arr[i]) = (arr[i], arr[0]);
                Heapify(arr, i, 0);
            }
        }

        private static void Heapify(int[] arr, int heapSize, int i)
        {
            int largest = i;
            int l = Left(i);
            int r = Right(i);

            if (l < heapSize && arr[l] > arr[largest])
                largest = l;

            if (r < heapSize && arr[r] > arr[largest])
                largest = r;

            if (largest != i)
            {
                (arr[i], arr[largest]) = (arr[largest], arr[i]);
                Heapify(arr, heapSize, largest);
            }
        }

 
        public static void RadixSort(int[] arr)
        {
            int n = arr.Length;
            if (n == 0) return;

            int max = 0;
            foreach (int x in arr)
                if (x > max) max = x;

            int[] output = new int[n];
            int[] count = new int[10];

            for (int exp = 1; max / exp > 0; exp *= 10)
                CountingSortByDigitInPlace(arr, output, count, exp);
        }

        private static void CountingSortByDigitInPlace(int[] arr, int[] output, int[] count, int exp)
        {
            int n = arr.Length;

            Array.Clear(count, 0, 10);

            for (int i = 0; i < n; i++)
                count[(arr[i] / exp) % 10]++;

            for (int i = 1; i < 10; i++)
                count[i] += count[i - 1];

            for (int i = n - 1; i >= 0; i--)
            {
                int digit = (arr[i] / exp) % 10;
                output[count[digit] - 1] = arr[i];
                count[digit]--;
            }

            for (int i = 0; i < n; i++)
                arr[i] = output[i];
        }

    }
}
