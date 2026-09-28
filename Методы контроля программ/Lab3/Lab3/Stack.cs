namespace Lab3 {
    public interface IStack {
        int Capacity { get; }
        void Push(int value);
        int Pop();
        int Top();
        bool Empty();
        int Size();
    }

    public class Stack : IStack {
        private readonly int[] _data;
        private int _size;

        public int Capacity { get; }

        public Stack(int capacity) {
            if (capacity <= 0)
                throw new ArgumentException("Stack capacity must be positive");
            Capacity = capacity;
            _data = new int[capacity];
            _size = 0;
        }

        public void Push(int value) {
            if (_size >= Capacity)
                throw new OverflowException("Stack overflow");
            _data[_size++] = value;
        }

        public int Pop() {
            if (_size == 0)
                throw new InvalidOperationException("Stack is empty");
            return _data[--_size];
        }

        public int Top() {
            if (_size == 0)
                throw new InvalidOperationException("Stack is empty");
            return _data[_size - 1];
        }

        public bool Empty() => _size == 0;
        public int Size() => _size;
    }
}