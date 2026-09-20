public class Stack {
    private int[] data;
    private int   size;

    public Stack(int capacity) {
        if (capacity <= 0)
            throw new IllegalArgumentException("Stack capacity must be positive");
        this.data = new int[capacity];
        this.size = 0;
    }

    public void push(int value) {
        if (size >= data.length)
            throw new IllegalStateException("Stack overflow");
        data[size++] = value;
    }

    public int pop() {
        if (size == 0)
            throw new java.util.NoSuchElementException("Stack is empty");
        return data[--size];
    }

    public int top() {
        if (size == 0)
            throw new java.util.NoSuchElementException("Stack is empty");
        return data[size - 1];
    }

    public boolean empty()    { return size == 0; }
    public int     size()     { return size; }
    public int     capacity() { return data.length; }
}