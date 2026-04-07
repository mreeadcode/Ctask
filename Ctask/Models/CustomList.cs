using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ctask.Models
{
    public class CustomList<T>
    {
        private T[] _items;
        public int Count { get; private set; }
        public int Capacity => _items.Length;
        public bool IsEmpty => Count == 0;


        public CustomList()
        {
            _items = Array.Empty<T>();
        }

        public CustomList(int capacity)
        {
            if (capacity < 0) throw new ArgumentOutOfRangeException(nameof(capacity));
            _items = new T[capacity];
        }

        public CustomList(params T[] items)
        {
            _items = new T[items.Length];
            Array.Copy(items, _items, items.Length);
            Count = items.Length;
        }

        public void Add(T item)
        {
            if (Count == Capacity)
            {
                Resize();
            }
            _items[Count] = item;
            Count++;
        }

        private void Resize()
        {
            int newCapacity = Capacity == 0 ? 4 : Capacity * 2;
            T[] newArray = new T[newCapacity];

            for (int i = 0; i < Count; i++)
            {
                newArray[i] = _items[i];
            }
            _items = newArray;
        }

        public int IndexOf(T item)
        {
            for (int i = 0; i < Count; i++)
            {
                if (EqualityComparer<T>.Default.Equals(_items[i], item))
                {
                    return i;
                }
            }
            return -1;
        }

        public bool Contains(T item) => IndexOf(item) != -1;

        public bool Remove(T item)
        {
            int index = IndexOf(item);
            if (index == -1) return false;

            RemoveAt(index);
            return true;
        }

        public void Clear()
        {
            _items = Array.Empty<T>();
            Count = 0;
        }

        public void TrimExcess()
        {
            if (Count < Capacity)
            {
                T[] newArray = new T[Count];
                for (int i = 0; i < Count; i++)
                {
                    newArray[i] = _items[i];
                }
                _items = newArray;
            }
        }

        public void PrintAll()
        {
            for (int i = 0; i < Count; i++)
            {
                Console.WriteLine(_items[i]);
            }
        }

        public void Insert(int index, T item)
        {
            if (index < 0 || index > Count)
                throw new IndexOutOfRangeException("Indeks diapazondan kənardır.");

            if (Count == Capacity) Resize();

            for (int i = Count; i > index; i--)
            {
                _items[i] = _items[i - 1];
            }

            _items[index] = item;
            Count++;
        }

        public void RemoveAt(int index)
        {
            if (index < 0 || index >= Count)
                throw new IndexOutOfRangeException("Indeks diapazondan kənardır.");

            for (int i = index; i < Count - 1; i++)
            {
                _items[i] = _items[i + 1];
            }

            _items[Count - 1] = default(T);
            Count--;
        }
    }
}
