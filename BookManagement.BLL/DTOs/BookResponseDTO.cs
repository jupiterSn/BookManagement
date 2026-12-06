using System;
using System.Collections.Generic;
using System.Text;

namespace BookManagement.BLL.DTOs
{
    public class BookResponseDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public bool IsAvailable { get; set; }
        public int? PublicationYear { get; set; }
    }
}
