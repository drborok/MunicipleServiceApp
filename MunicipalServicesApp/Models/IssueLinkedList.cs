namespace MunicipalServicesApp.Models
{
    public class IssueLinkedList
    {
        private Node<Issue>? head;
        public int Count { get; private set; } 

        public void Add(Issue issue)
        {
            var node = new Node<Issue>(issue);
            if (head == null) head = node;
            else
            {
                var current = head;
                while (current.Next != null) current = current.Next;
                current.Next = node;
            }
            Count++;
        }
        public IEnumerable<Issue> ToEnumerable()
        {
            var current = head;
            while (current != null)
            {
                yield return current.Data;
                current = current.Next;
            }
        }
        public Issue? FindById(Guid id)
        {
            var current = head;
            while (current != null)
            {
                if (current.Data.Id == id) return current.Data;
                current = current.Next;
            }
            return null;
        }
    }
}
