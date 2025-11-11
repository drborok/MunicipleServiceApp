using System.Collections.Generic;
using System.Linq;

namespace MunicipalServicesApp.Services
{
    public class DepartmentNode
    {
        public string Code { get; set; } = "";
        public string Name { get; set; } = "";
        public DepartmentNode(string code, string name)
        {
            Code = code; Name = name;
        }
    }

    public class DepartmentGraph
    {
        private readonly Dictionary<string, List<string>> _adj = new();

        public void AddDepartment(string code)
        {
            if (!_adj.ContainsKey(code)) _adj[code] = new List<string>();
        }

        public void Connect(string from, string to)
        {
            AddDepartment(from); AddDepartment(to);
            if (!_adj[from].Contains(to)) _adj[from].Add(to);
        }

        public IEnumerable<string> GetNeighbors(string code)
        {
            if (_adj.TryGetValue(code, out var list)) return list;
            return Enumerable.Empty<string>();
        }

        public IEnumerable<string> Departments() => _adj.Keys;
    }
}
