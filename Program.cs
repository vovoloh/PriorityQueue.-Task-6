using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Task6
{
    public interface QCompare<T>
    {
        int Compare(T x, T y);
    }
    public class ComparerAdapter<T> : QCompare<T>
    {
        private readonly IComparer<T> comparer;

        public ComparerAdapter(IComparer<T> comparer = null)
        {
            this.comparer = comparer ?? Comparer<T>.Default;
        }

        public int Compare(T x, T y) => comparer.Compare(x, y);
    }

    public class PriorityQueue<T>
    {
        private MinHeap<T> heap;
        private QCompare<T> comparator;

        public PriorityQueue()
        {
            comparator = new ComparerAdapter<T>();
            heap = new MinHeap<T>(comparator);
        }

        public PriorityQueue(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            comparator = new ComparerAdapter<T>();
            heap = new MinHeap<T>(comparator);
            foreach (var item in a)
            {
                heap.Insert(item);
            }
        }

        public PriorityQueue(int initialCapacity)
        {
            comparator = new ComparerAdapter<T>();
            heap = new MinHeap<T>(comparator);
        }

        public PriorityQueue(int initialCapacity, QCompare<T> comp)
        {
            comparator = comp ?? new ComparerAdapter<T>();
            heap = new MinHeap<T>(comparator);
        }

        public PriorityQueue(PriorityQueue<T> c)
        {
            if (c == null)
                throw new ArgumentNullException(nameof(c));

            comparator = c.comparator;
            heap = new MinHeap<T>(comparator);

            var elements = c.ToArray();
            foreach (var element in elements)
            {
                heap.Insert(element);
            }
        }

        public void Add(T e)
        {
            heap.Insert(e);
        }

        public void AddAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            foreach (var item in a)
            {
                heap.Insert(item);
            }
        }
        public void Clear()
        {
            heap.Clear();
        }
        public bool Contains(object o)
        {
            if (o is T item)
            {
                return heap.Contains(item);
            }
            return false;
        }
        public bool ContainsAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            foreach (var item in a)
            {
                if (!heap.Contains(item))
                    return false;
            }
            return true;
        }
        public bool IsEmpty() => heap.IsEmpty;
        public bool Remove(object o)
        {
            if (o is T item)
            {
                return heap.Remove(item);
            }
            return false;
        }
        public void RemoveAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            foreach (var item in a)
            {
                heap.Remove(item);
            }
        }

        public void RetainAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            var itemsToKeep = new List<T>();
            var allItems = heap.ToList();

            foreach (var item in allItems)
            {
                if (Array.IndexOf(a, item) >= 0)
                {
                    itemsToKeep.Add(item);
                }
            }
            heap.Clear();
            foreach (var item in itemsToKeep)
            {
                heap.Insert(item);
            }
        }

        public int Size() => heap.Count;

        public T[] ToArray() => heap.ToArray();

        public T[] ToArray(T[] a)
        {
            if (a == null)
                return heap.ToArray();

            var heapArray = heap.ToArray();
            if (a.Length < heapArray.Length)
            {
                a = new T[heapArray.Length];
            }

            Array.Copy(heapArray, a, heapArray.Length);
            if (a.Length > heapArray.Length)
            {
                a[heapArray.Length] = default(T);
            }
            return a;
        }
        public T Element()
        {
            if (heap.IsEmpty)
                throw new InvalidOperationException("Очередь пуста");

            return heap.GetMin();
        }

        public bool Offer(T obj)
        {
            try
            {
                heap.Insert(obj);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public T Peek() => heap.IsEmpty ? default(T) : heap.GetMin();

        public T Poll()
        {
            if (heap.IsEmpty)
                return default(T);

            return heap.RemoveMin();
        }
    }
    public class MinHeap<T>
    {
        private readonly List<T> heap;
        private readonly QCompare<T> comparator;

        public MinHeap(QCompare<T> comp)
        {
            comparator = comp;
            heap = new List<T>();
        }

        public MinHeap(T[] array, QCompare<T> comp)
        {
            comparator = comp;
            heap = new List<T>(array ?? throw new ArgumentNullException(nameof(array)));
            BuildHeap();
        }

        public int Count => heap.Count;
        public bool IsEmpty => heap.Count == 0;

        public T GetMin()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Куча пуста");
            return heap[0];
        }

        public T RemoveMin()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Куча пуста");

            T min = heap[0];
            heap[0] = heap[Count - 1];
            heap.RemoveAt(Count - 1);
            if (!IsEmpty)
                SiftDown(0);
            return min;
        }

        public void Insert(T value)
        {
            heap.Add(value);
            SiftUp(Count - 1);
        }

        public void Clear()
        {
            heap.Clear();
        }

        public bool Contains(T item)
        {
            return heap.Contains(item);
        }

        public bool Remove(T item)
        {
            int index = heap.IndexOf(item);
            if (index == -1)
                return false;

            RemoveAt(index);
            return true;
        }

        public T[] ToArray() => heap.ToArray();

        public List<T> ToList() => new List<T>(heap);

        private void RemoveAt(int index)
        {
            if (index < 0 || index >= Count)
                return;
            heap[index] = heap[Count - 1];
            heap.RemoveAt(Count - 1);

            if (index < Count)
            {
                SiftDown(index);
                if (index > 0 && Compare(heap[index], heap[(index - 1) / 2]) < 0)
                {
                    SiftUp(index);
                }
            }
        }

        private void BuildHeap()
        {
            for (int i = Count / 2 - 1; i >= 0; i--)
            {
                SiftDown(i);
            }
        }

        private void SiftUp(int i)
        {
            while (i > 0)
            {
                int parent = (i - 1) / 2;
                if (Compare(heap[i], heap[parent]) < 0)
                {
                    Swap(i, parent);
                    i = parent;
                }
                else
                {
                    break;
                }
            }
        }

        private void SiftDown(int i)
        {
            while (i * 2 + 1 < Count)
            {
                int l = 2 * i + 1;
                int r = 2 * i + 2;
                int minChild = l;

                if (r < Count && Compare(heap[r], heap[l]) < 0)
                    minChild = r;

                if (Compare(heap[i], heap[minChild]) <= 0)
                    break;

                Swap(i, minChild);
                i = minChild;
            }
        }

        private void Swap(int i, int j)
        {
            T temp = heap[i];
            heap[i] = heap[j];
            heap[j] = temp;
        }

        private int Compare(T a, T b) => comparator.Compare(a, b);
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Тестирование MyPriorityQueue:");
            var queue = new PriorityQueue<int>();
            var queue1 = new PriorityQueue<int>();
            queue.Add(51);
            queue.Add(52);
            queue.Add(6);
            queue.Add(9);
            queue.Add(30);
            queue.Add(10);

            Console.WriteLine("Размер очереди: " + queue.Size());
            Console.WriteLine("Первый элемент: " + queue.Peek());

            Console.Write("Извлечение всех элементов: ");
            while (!queue.IsEmpty())
            {
                Console.Write($"{queue.Poll()} ");
            }
            Console.WriteLine();

            Console.WriteLine("Создание очереди из массива");
            queue1.AddAll(new[] { 7, 8, 9, 10 });
            Console.WriteLine($"Есть ли 6 в очереди: {queue1.Contains(6)}");
            Console.WriteLine($"Есть ли 7 в очереди: {queue1.Contains(7)}");

            Console.Write("Элементы очереди: ");
            while (!queue1.IsEmpty())
            {
                Console.Write($"{queue1.Poll()} ");
            }
            Console.WriteLine();   
        }
    }
}