using System;
using System.Collections.Generic;

namespace MunicipalServicesApp.DataStructures
{
    // A simple binary min-heap; smaller Priority value => higher priority.
    public class BinaryMinHeap<T>
    {
        private List<(int priority, T item)> _data = new();

        public int Count => _data.Count;

        public void Push(int priority, T item)
        {
            _data.Add((priority, item));
            SiftUp(_data.Count - 1);
        }

        public T Pop()
        {
            if (_data.Count == 0) throw new InvalidOperationException("Heap empty");
            var root = _data[0].item;
            _data[0] = _data[^1];
            _data.RemoveAt(_data.Count - 1);
            if (_data.Count > 0) SiftDown(0);
            return root;
        }

        public (int priority, T item) Peek()
        {
            if (_data.Count == 0) throw new InvalidOperationException("Heap empty");
            return _data[0];
        }

        private void SiftUp(int idx)
        {
            while (idx > 0)
            {
                int parent = (idx - 1) / 2;
                if (_data[idx].priority < _data[parent].priority)
                {
                    var tmp = _data[idx]; _data[idx] = _data[parent]; _data[parent] = tmp;
                    idx = parent;
                }
                else break;
            }
        }

        private void SiftDown(int idx)
        {
            int n = _data.Count;
            while (true)
            {
                int left = idx * 2 + 1;
                int right = left + 1;
                int smallest = idx;
                if (left < n && _data[left].priority < _data[smallest].priority) smallest = left;
                if (right < n && _data[right].priority < _data[smallest].priority) smallest = right;
                if (smallest == idx) break;
                var tmp = _data[idx]; _data[idx] = _data[smallest]; _data[smallest] = tmp;
                idx = smallest;
            }
        }

        public bool IsEmpty() => _data.Count == 0;

        public IEnumerable<T> Items()
        {
            foreach (var pair in _data) yield return pair.item;
        }
    }
}
