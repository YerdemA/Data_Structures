namespace VeriYapilar_Queue;

public class Queue
{
    private Node _head;
    private Node _tail;

    public Queue()
    {
        _head = null;
        _tail = null;
    }

    public void Enqueue(string name)
    {
        Node newNode = new Node(name);
        if (_head == null)
        {
            _head = newNode;
            _tail = newNode;
        }
        else
        {
            _tail.Next = newNode;
            _tail = newNode;
        }
    }

    public string Dequeue()
    {
        if (_head == null)
        {
            return null; // "The queue is empty!"
        }
        
        string tempName =  _head.Name;
        _head = _head.Next;

        if (_head == null)
        {
            _tail = null;
        }
        
        return tempName;
    }

    public string PeekHead()
    {
        if (_head == null) return "The queue is empty!";
        return _head.Name;
    }
    
    public string PeekTail()
    {
        if (_head == null) return "The queue is empty!";
        return _tail.Name;
    }
}