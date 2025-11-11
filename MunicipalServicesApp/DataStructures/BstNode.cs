namespace MunicipalServicesApp.DataStructures
{
    public class BstNode<T>
    {
        public string Key { get; set; } = "";
        public T Value { get; set; } = default!;
        public BstNode<T>? Left { get; set; }
        public BstNode<T>? Right { get; set; }

        public BstNode(string key, T value)
        {
            Key = key;
            Value = value;
        }
    }
}
