using System;
using System.Collections.Generic;
using System.Text;
using BookManagement.BLL.DTOs;

namespace BookManagement.BLL.Services
{
    public interface IBookService
    {
        IEnumerable<BookResponseDTO> GetAll();

        BookResponseDTO? GetById(int id);

        BookResponseDTO Add(BookRequestDTO request);

        bool Update(int id, BookRequestDTO request);

        bool Delete(int id);
    }
}