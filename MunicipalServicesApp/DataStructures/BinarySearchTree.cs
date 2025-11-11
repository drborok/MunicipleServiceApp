using System;
using System.Collections.Generic;

namespace MunicipalServicesApp.DataStructures
{
    public class BinarySearchTree<T>
    {
        public BstNode<T>? Root { get; private set; }

        public void Insert(string key, T value)
        {
            Root = Insert(Root, key, value);
        }

        private BstNode<T> Insert(BstNode<T>? node, string key, T value)
        {
            if (node == null) return new BstNode<T>(key, value);

            int cmp = string.Compare(key, node.Key, StringComparison.Ordinal);
            if (cmp < 0) node.Left = Insert(node.Left, key, value);
            else if (cmp > 0) node.Right = Insert(node.Right, key, value);
            else node.Value = value; // update existing
            return node;
        }

        public T? Search(string key)
        {
            var node = Root;
            while (node != null)
            {
                int cmp = string.Compare(key, node.Key, StringComparison.Ordinal);
                if (cmp == 0) return node.Value;
                node = cmp < 0 ? node.Left : node.Right;
            }
            return default;
        }

        public bool Remove(string key)
        {
            bool removed;
            Root = Remove(Root, key, out removed);
            return removed;
        }

        private BstNode<T>? Remove(BstNode<T>? node, string key, out bool removed)
        {
            removed = false;
            if (node == null) return null;
            int cmp = string.Compare(key, node.Key, StringComparison.Ordinal);
            if (cmp < 0) node.Left = Remove(node.Left, key, out removed);
            else if (cmp > 0) node.Right = Remove(node.Right, key, out removed);
            else
            {
                removed = true;
                // case: one or zero children
                if (node.Left == null) return node.Right;
                if (node.Right == null) return node.Left;
                // two children: find min in right
                var min = Min(node.Right);
                node.Key = min.Key;
                node.Value = min.Value;
                node.Right = Remove(node.Right, node.Key, out _);
            }
            return node;
        }

        private BstNode<T> Min(BstNode<T> node)
        {
            while (node.Left != null) node = node.Left;
            return node;
        }

        public IEnumerable<T> InOrderValues()
        {
            var stack = new Stack<BstNode<T>?>(); // iterative
            var cur = Root;
            while (stack.Count > 0 || cur != null)
            {
                while (cur != null)
                {
                    stack.Push(cur);
                    cur = cur.Left;
                }
                cur = stack.Pop();
                yield return cur.Value;
                cur = cur.Right;
            }
        }
    }
}
