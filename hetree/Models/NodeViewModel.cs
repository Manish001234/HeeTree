using System.Collections.Generic;

namespace YourProjectNamespace.Models
{
    public class NodeViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<NodeViewModel> Children { get; set; } = new List<NodeViewModel>();
    }
}
