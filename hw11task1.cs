
public static class Program
{


    public class MyList<T>
    {
        private T[] _buffer;
        private int _size;
        private int _capacity;

        public MyList() : this(4)
        {

        }

        public MyList(int capacity)
        {
            if (capacity < 1) throw new ArgumentException("MyList(int capacity)");
            _capacity = capacity;
            _buffer = new T[_capacity];
            _size = 0;
        }

        public MyList(int count, T defaultValue)
        {
            if (count < 0) throw new ArgumentException("MyList(int count, T defaultValue)");
            _capacity = count;
            _buffer = new T[count];
            _size = count;

            for (int i = 0; i < count; i++)
            {
                _buffer[i] = defaultValue;
            }
        }

        public int Size
        {
            get { return _size; }
        }

        public int Capacity
        {
            get { return _capacity; }
            set
            {
                if (value < 1) throw new ArgumentException("public int Capacity");
                T[] newBuffer = new T[value];
                int newSize = Math.Min(value, _size);

                for (int i = 0; i < newSize; i++)
                {
                    newBuffer[i] = _buffer[i];
                }
                _buffer = newBuffer;
                _size = newSize;
                _capacity = value;
            }
        }

        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= _size) throw new IndexOutOfRangeException();
                return _buffer[index];
            }
            set
            {
                if (index < 0 || index >= _size) throw new IndexOutOfRangeException();
                _buffer[index] = value;
            }

        }

        public void Insert(int index, T element)
        {
            if (index < 0 || index > _size) throw new IndexOutOfRangeException();

            if (_size == _capacity) Capacity = _capacity * 2;

            for (int i = _size; i > index; i--)
            {
                _buffer[i] = _buffer[i - 1];
            }

            _buffer[index] = element;
            _size++;
        }

        public void Add(T element)
        {
            Insert(_size, element);
        }

        public void Erase(int index)
        {
            if (index < 0 || index >= _size) throw new IndexOutOfRangeException();

            for (int i = index; i < _size - 1; i++)
            {
                _buffer[i] = _buffer[i + 1];
            }

            _size -= 1;
            Array.Clear(_buffer, _size, 1);

        }



        public int IndexOf(T element) {
            for (int i = 0; i < _size; i++)
            {
                if (EqualityComparer<T>.Default.Equals(_buffer[i], element))
                {
                    return i;
                }
            }

            return -1;
        }
        public bool Contains(T element) {
            return IndexOf(element) >= 0;
        }


        public void Clear() {
            _buffer = new T[4];
            _size = 0;
            _capacity = 4;
        }

        public void Reverse() {
            for (int l = 0; l < _size / 2; l++)
            {
                int r = _size - 1 - l;
                T temp = _buffer[l];
                _buffer[l] = _buffer[r];
                _buffer[r] = temp;
            }
        }

        public MyList<T> Filter(Predicate<T> condition) {
            MyList<T> result = new MyList<T>();
            for (int i = 0; i < _size; i++)
            {
                T element = _buffer[i];
                if (condition(element))
                {
                    result.Add(element);
                }
            }
            return result;
        }

    }

    public static void Main() {
        // Конструктор с заполнением
        MyList<int> health = new MyList<int>(5, 100);
        // health: [100, 100, 100, 100, 100], Size=5, Capacity=5
        health[2] = 75;
        // health: [100, 100, 75, 100, 100]
        health.Add(50);
        // реаллокация: Capacity стал 10
        // health: [100, 100, 75, 100, 100, 50], Size=6
        health.Insert(0, 200);
        // health: [200, 100, 100, 75, 100, 100, 50], Size=7
        health.Erase(3);
        // health: [200, 100, 100, 100, 100, 50], Size=6
        Console.WriteLine(health.Contains(100));  // True
        Console.WriteLine(health.IndexOf(50));    
        // 5
        Console.WriteLine(health.IndexOf(999));   
        // -1
        var wounded = health.Filter(hp => hp < 100);
        // wounded: [50], Size=1
        health.Reverse();
        // health: [50, 100, 100, 100, 100, 200]
        health.Clear();
        // health: [], Size=0, Capacity=4
    }   
}


//True
//5
//-1