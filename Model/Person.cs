using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace huit_nhom1_Neoj4.Model
{
    public class Person
    {
        public string Name { get; set; }
        public string Gender { get; set; }
        public string Birth { get; set; }
        public Dictionary<string, string> CustomProperties { get; set; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    }
}
