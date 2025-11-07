using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Task6
{
    public class PriorityQueue<T>
    {
        private T[] queue;
        private int capacity;
        private int size;
        private IComparer<T> comparator;
        public PriorityQueue()
        {
            capacity = 11;
            queue = new T[capacity];
            comparator = Comparer<T>.Default;
            size = 0;
        }
        public PriorityQueue(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            capacity = a.Length;
            queue = new T[capacity];
            Array.Copy(a, queue, a.Length);
            comparator = Comparer<T>.Default;
            size = a.Length;
            BuildHeap();
        }
        public PriorityQueue(int initialCapacity)
        {
            capacity = initialCapacity;
            queue = new T[capacity];
            comparator = Comparer<T>.Default;
            size = 0;
        }

        public PriorityQueue(int initialCapacity, IComparer<T> comp)
        {
            capacity = initialCapacity;
            queue = new T[capacity];
            comparator = comp ?? Comparer<T>.Default;
            size = 0;
        }
        public PriorityQueue(PriorityQueue<T> other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            capacity = other.capacity;
            comparator = other.comparator;
            queue = new T[capacity];
            Array.Copy(other.queue, queue, other.size);
            size = other.size;
        }

        public void Add(T e)
        {
            if (size >= capacity)
            {
                int newCapacity = capacity < 64 ? capacity + 2 : capacity + capacity / 2;
                Array.Resize(ref queue, newCapacity);
                capacity = newCapacity;
            }
            queue[size] = e;
            SiftUp(size);
            size++;
        }

        public void AddAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            foreach (var x in a)
            {
                Add(x);
            }
        }

        public void Clear()
        {
            Array.Clear(queue, 0, size);
            size = 0;
        }

        public bool Contains(object o)
        {
            if (o is T item)
            {
                for (int i = 0; i < size; i++)
                {
                    if (EqualityComparer<T>.Default.Equals(queue[i], item))
                        return true;
                }
            }
            return false;
        }
        public bool ContainsAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            return a.All(item => Contains(item));
        }

        public bool IsEmpty() => size == 0;

        public bool Remove(object o)
        {
            if (o is T item)
            {
                for (int i = 0; i < size; i++)
                {
                    if (EqualityComparer<T>.Default.Equals(queue[i], item))
                    {
                        RemoveAt(i);
                        return true;
                    }
                }
            }
            return false;
        }

        public void RemoveAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            foreach (var item in a)
            {
                Remove(item);
            }
        }

        public void RetainAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            var ret = new List<T>();
            for (int i = 0; i < size; i++)
            {
                if (a.Contains(queue[i]))
                {
                    ret.Add(queue[i]);
                }
            }
            Clear();
            foreach (var x in ret)
            {
                Add(x);
            }
        }
        public int Size() => size;

        public T[] ToArray()
        {
            var result = new T[size];
            Array.Copy(queue, result, size);
            return result;
        }

        public T[] ToArray(T[] a)
        {
            if (a == null)
                return ToArray();

            if (a.Length < size)
            {
                a = new T[size];
            }

            Array.Copy(queue, a, size);
            if (a.Length > size)
            {
                a[size] = default(T);
            }
            return a;
        }

        public T Element()
        {
            if (size == 0)
                throw new InvalidOperationException("Очередь пуста");

            return queue[0];
        }

        public bool Offer(T obj)
        {
            try
            {
                Add(obj);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public T Peek() => size == 0 ? default(T) : queue[0];

        public T Poll()
        {
            if (size == 0)
                return default(T);

            return RemoveAt(0);
        }
        private void BuildHeap()
        {
            for (int i = size / 2 - 1; i >= 0; i--)
            {
                SiftDown(i);
            }
        }
        private void SiftUp(int i)
        {
            while (i > 0)
            {
                int j = (i - 1) / 2;
                if (Compare(queue[i], queue[j]) < 0)
                {
                    T temp = queue[i];
                    queue[i] = queue[j];
                    queue[j] = temp;
                    i = j;
                }
                else
                {
                    break;
                }
            }
        }
        private void SiftDown(int i)
        {
            while (i * 2 + 1 < size)
            {
                int leftI = 2 * i + 1;
                int rightI = 2 * i + 2;
                int minChild = leftI;
                if (rightI < size && Compare(queue[rightI], queue[leftI]) < 0)
                    minChild = rightI;
                if (Compare(queue[i], queue[minChild]) <= 0)
                    break;
                T temp = queue[i];
                queue[i] = queue[minChild];
                queue[minChild] = temp;
                i = minChild;
            }
        }

        private T RemoveAt(int index)
        {
            T result = queue[index];
            size--;
            queue[index] = queue[size];
            queue[size] = default(T);

            if (index < size)
            {
                SiftDown(index);
                if (index > 0 && Compare(queue[index], queue[(index - 1) / 2]) < 0)
                {
                    SiftUp(index);
                }
            }
            return result;
        }
        private int Compare(T a, T b) => comparator.Compare(a, b);
    }

    class Program
    {
        static void Main(string[] args)
        {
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
            while (!queue.IsEmpty())
            {
                Console.Write($"{queue.Poll()} ");
            }
            Console.WriteLine();

            Console.WriteLine("Удаление очереди"); queue.Clear();

            Console.WriteLine("Создание очереди из массива");
            queue1.AddAll(new[] { 7, 8, 9, 10 });
            Console.WriteLine($"Есть ли 6 в очереди: {queue1.Contains(6)}");
            Console.WriteLine($"Есть ли 7 в очереди: {queue1.Contains(7)}");
            while (!queue1.IsEmpty())
            {
                Console.Write($"{queue1.Poll()} ");
            }
            Console.WriteLine();
            



            while (!queue1.IsEmpty())
            {
                Console.WriteLine("Извлеченный элемент: " + queue1.Poll());
            }
        }
    }
}