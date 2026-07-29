using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace huit_nhom1_Neoj4.Model
{
    public class Relationships
    {
        // Neo4j Internal Relationship Id
        public long Id { get; set; }

        // Node bắt đầu (Tên hoặc ID)
        public string StartNodeId { get; set; }

        // Node kết thúc (Tên hoặc ID)
        public string EndNodeId { get; set; }

        // Ví dụ: KNOWS, WORKS_AT, FRIEND_OF...
        public string Type { get; set; }

        // Thuộc tính của Relationship
        public Dictionary<string, object> Properties { get; set; }
            = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
    }
}
