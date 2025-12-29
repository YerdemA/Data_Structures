namespace VeriYapilari_Stack;

public class Stack
{
    private Node _top;

    public Stack()
    {
        _top = null;
    }

    public void Push(string value)
    {
        Node newNode = new Node(value);
        if (_top == null) _top = newNode;
        else
        {
            newNode.Next = _top;
            _top = newNode;
        }
    }

    public string Pop()
    {
        if (_top == null) return null; // "Stack empty"
        
        string tempValue = _top.Value;
        _top = _top.Next;
        
        return tempValue;
    }
    
    public string Peek(){
        if (_top == null) return "Stack empty";
        return _top.Value;
    }
}