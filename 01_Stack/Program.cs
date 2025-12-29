namespace VeriYapilari_Stack;

class Program
{
    static void Main(string[] args)
    {
        Stack stack = new Stack();
        stack.Push("D1");
        stack.Push("D2");
        stack.Push("D3");

        Console.WriteLine("Top : " + stack.Peek());
        
        Console.WriteLine("Removed from stack : " + stack.Pop());
        Console.WriteLine("Removed from stack : " + stack.Pop());
        
        stack.Push("D4");
        stack.Push("D5");
        
        Console.WriteLine("Top : " + stack.Peek());
    }
}