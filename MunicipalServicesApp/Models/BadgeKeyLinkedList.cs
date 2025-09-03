namespace MunicipalServicesApp.Models
{
    public class BadgeKeyLinkedList
    {
        private Node<string>? head;
        public int Count { get; private set; }

        public void Add(string key)
        {
            if (Contains(key)) return; // prevent duplicates
            var node = new Node<string>(key);
            if (head == null) head = node;
            else
            {
                var current = head;
                while (current.Next != null) current = current.Next;
                current.Next = node;
            }
            Count++;
        }

        public bool Contains(string key)
        {
            var current = head;
            while (current != null)
            {
                if (current.Data == key) return true;
                current = current.Next;
            }
            return false;
        }

        public IEnumerable<string> ToEnumerable()
        {
            var current = head;
            while (current != null)
            {
                yield return current.Data;
                current = current.Next;
            }
        }
    }
}
