using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp2.Models
{
    public class Document
    {
        public int Id { get; set; }
        public string Number { get; set; } = string.Empty;   
        public string Title { get; set; } = string.Empty;
        public DateTime RegDate { get; set; } = DateTime.Now;

        public int DocTypeId { get; set; }
        public DocType DocType { get; set; } = null!;

        public int DocStatusId { get; set; }
        public DocStatus DocStatus { get; set; } = null!;
    }
}