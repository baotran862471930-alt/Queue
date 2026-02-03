namespace Queue;
public class Node
{
    private int data;
    private Node next;
    public int Data { get { return data; } set { data = value; } }
    public Node Next { get { return next; } set { next = value; } }
    public Node() { }
    public Node(int data)
    {
        Data = data;
        Next = null;
    }
}