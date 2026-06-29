using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp2.Models
{
    public class DocStatus
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public List<Document> Documents { get; set; } = new();
    }
}