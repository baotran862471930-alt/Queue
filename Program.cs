namespace Queue;

class Program
{
    static void Main(string[] args)
    {
        IntQueue arr = new IntQueue(5);
        ListQueue list = new ListQueue();
        do
        {
            Console.WriteLine("-----------------------");
            Console.WriteLine("1. Nhap Queue (Array): ");
            Console.WriteLine("2. Xuat Queue (Array): ");
            Console.WriteLine("3. Phan tu dau Queue (Array): ");
            Console.WriteLine("4. Phan tu cuoi Queue (Array): ");
            Console.WriteLine("5. Hien thi Queue (Array): ");
            Console.WriteLine("6. Nhap Queue (List): ");
            Console.WriteLine("7. Xuat Queue (List): ");
            Console.WriteLine("8. Phan tu dau Queue (Array): ");
            Console.WriteLine("9. Phan tu cuoi Queue (Array): ");
            Console.WriteLine("10. Hien thi Queue (List): ");

            Console.WriteLine("0. Thoat");
            Console.WriteLine("Nhap lua chon: ");
            int choice = int.Parse(Console.ReadLine());
            switch (choice)
            {
                case 1:
                    Console.WriteLine("Nhap phan tu can them: ");
                    int newItem = int.Parse(Console.ReadLine());
                    arr.EnQueue(newItem);
                    break;
                case 2:
                    int outItem;
                    arr.DeQueue(out outItem);
                    Console.WriteLine(outItem + " ; ");
                    break;
                case 3:
                    int frontItem;
                    arr.DeQueue(out frontItem);
                    Console.WriteLine(frontItem + " ; ");
                    break;
                case 4:
                    int rearItem;
                    arr.DeQueue(out rearItem);
                    Console.WriteLine(rearItem + " ; ");
                    break;
                case 5:
                    arr.DisplayQueue();
                    break;
                case 6:
                    Console.WriteLine("Nhap x(-1 ket thuc): ");
                    int l = int.Parse(Console.ReadLine());
                    list.EnQueue(l);
                    break;
                case 7:
                    int outlist;
                    list.DeQueue(out outlist);
                    Console.WriteLine(outlist + " ; ");
                    break;
                case 8:
                    int frontList;
                    list.DeQueue(out frontList);
                    Console.WriteLine(frontList + " ; ");
                    break;
                case 9:
                    int rearList;
                    list.DeQueue(out rearList);
                    Console.WriteLine(rearList + " ; ");
                    break;
                case 10:
                    list.DisplayQueue();
                    break;
            }
        } while (true);
    }
}