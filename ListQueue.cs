namespace Queue;
public class ListQueue
{
    private Node front;
    private Node rear;

    public Node Front { get { return front; } set { front = value; } }
    public Node Rear { get { return rear; } set { rear = value; } }

    public ListQueue()
    {
        front = null;
        rear = null;
    }

    public bool IsEmpty()
    {
        return front == null;
    }

    public void EnQueue(int newList)
    {
        Node newNode = new Node(newList);
        if (IsEmpty())
        {
            front = rear = newNode;
        }
        else
        {
            rear.Next = newNode;
            rear = newNode;
        }
    }

    public bool DeQueue(out int outList)
    {
        outList = 0;
        if (IsEmpty())
            return false;
        outList = front.Data;
        front = front.Next;
        if (front == null)
            rear = null;
        return true;
    }

    public bool GetFront(out int frontList)
    {
        frontList = 0;
        if (IsEmpty())
            return false;
        frontList = front.Data;
        return true;
    }
    public bool GetRear(out int rearList)
    {
        rearList = 0;
        if (IsEmpty())
        {
            Console.WriteLine("Queue rong!");
            return false;
        }
        else
        {
            rearList = rear.Data;
            return true;
        }
    }
    public void DisplayQueue()
    {
        Node p =front;
        while(p!=null)
        {
            Console.Write(p.Data + " ; ");
            p =p.Next;
        }
    }
}