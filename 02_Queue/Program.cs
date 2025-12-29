namespace VeriYapilar_Queue;

class Program
{
    static void Main(string[] args)
    {
        Queue queue = new Queue();
        
        queue.Enqueue("D1");
        queue.Enqueue("D2");
        queue.Enqueue("P3");
        
        Console.WriteLine("Head : " + queue.PeekHead());
        Console.WriteLine("Tail : " + queue.PeekTail());
        
        Console.WriteLine("Removed from queue : " + queue.Dequeue());
        Console.WriteLine("Removed from queue : " + queue.Dequeue());
        
        queue.Enqueue("D4");
        queue.Enqueue("D5");
        
        Console.WriteLine("Head : " + queue.PeekHead());
        Console.WriteLine("Tail : " + queue.PeekTail());
    }
}