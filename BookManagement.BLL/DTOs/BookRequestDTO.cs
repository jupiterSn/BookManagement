using System;
using System.Collections.Generic;
using System.Text;

namespace BookManagement.BLL.DTOs
{
    public class BookRequestDTO
    {
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public int? PublicationYear { get; set; }
    }
}
