namespace Queue;
public class IntQueue
{
    int front;
    int rear;
    int[] array;
    int max;
    
    public int[] Array { get => array; set => array = value; }
    public int Max { get => max; set => max = value; }
    public int Front { get => front; set => front = value; }
    public int Rear { get => rear; set => rear = value; }

    public IntQueue() { }
    public IntQueue(int m) 
    {
        array = new int[m];
        max = m;
        front = -1;
        rear = -1;
    }
    public bool IsFull()
    {
        return (rear+1)%max == front;
    }
    public bool IsEmpty()
    {
        return front == -1;
    }
    public bool EnQueue(int newItem)
    {
        if (IsFull())
            return false;
        else if (IsEmpty())
            front = rear = 0;
        else
            rear = (rear + 1) % max;
        array[rear] = newItem;
        return true;
    }
    public bool DeQueue(out int outItem)
    {
        outItem = 0;
        if (IsEmpty())
            return false;
        outItem = array[front];
        if (front == 0 && rear == 0)
            front = rear = -1;
        else if (front == max - 1)
            front = 0;
        else
            front = (front + 1) % max;
        return true;
    }
    public bool GetFront(out int frontItem)
    {
        frontItem = 0;
        if (IsEmpty())
        {
            Console.WriteLine("Queue rong!");
            return false;
        }
        else
        {
            frontItem = array[front];
            return true;
        }
    }
    public bool GetRear(out int rearItem)
    {
        rearItem = 0;
        if (IsEmpty())
        {
            Console.WriteLine("Queue rong!");
            return false;
        }
        else
        {
            rearItem = array[rear];
            return true;
        }
    }
    public void DisplayQueue()
    {
        if (IsEmpty())
        {
            Console.WriteLine("Queue rong!");
        }
        else
        {
            if(rear >= front)
            {
                for(int i =front; i <=rear; i++)
                    Console.WriteLine(array[i]+" ; ");
            }
            else
            {
                for (int i = front; i < max; i++)
                    Console.WriteLine(array[i] + " ; ");
                for(int i = 0; i <= rear; i++)
                    Console.WriteLine(array[i] + " ; ");
            }
                Console.WriteLine();
        }
    }
}