public class LRUCache
{
    public class Node
    {
        public int key;
        public int value;
        public Node prev;
        public Node next;

        public Node(int key, int value)
        {
            this.key = key;
            this.value = value;
        }
    }

    private Dictionary<int, Node> cache;
    private int capacity;

    private Node left;
    private Node right;

    public LRUCache(int capacity)
    {
        this.capacity = capacity;
        cache = new Dictionary<int, Node>();

        left = new Node(0, 0);
        right = new Node(0, 0);

        left.next = right;
        right.prev = left;
    }

    private void Remove(Node node)
    {
        Node prev = node.prev;
        Node next = node.next;

        prev.next = next;
        next.prev = prev;
    }

    private void Insert(Node node)
    {
        Node prev = right.prev;

        prev.next = node;
        node.prev = prev;

        node.next = right;
        right.prev = node;
    }

    public int Get(int key)
    {
        if (!cache.ContainsKey(key))
            return -1;

        Node node = cache[key];

        Remove(node);
        Insert(node);

        return node.value;
    }

    public void Put(int key, int value)
    {
        if (cache.ContainsKey(key))
        {
            Node node = cache[key];
            node.value = value;

            Remove(node);
            Insert(node);

            return;
        }

        Node newNode = new Node(key, value);

        cache[key] = newNode;
        Insert(newNode);

        if (cache.Count > capacity)
        {
            Node lru = left.next;

            Remove(lru);
            cache.Remove(lru.key);
        }
    }
}