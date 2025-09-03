namespace MunicipalServicesApp.Models
{
    public class BadgeLinkedList
    {
        private Node<Badge>? head;
        public int Count { get; private set; }

        public void Add(Badge badge)
        {
            var node = new Node<Badge>(badge);
            if (head == null) head = node;
            else
            {
                var current = head;
                while (current.Next != null) current = current.Next;
                current.Next = node;
            }
            Count++;
        }
        public IEnumerable<Badge> ToEnumerable()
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
