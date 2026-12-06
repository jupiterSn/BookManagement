using System;
using System.Collections.Generic;
using System.Text;
using BookManagement.DAL.Models;

namespace BookManagement.DAL.Repositories
{
    public interface IBookRepository
    {
        IEnumerable<Book> GetAll();

        Book? GetById(int id);

        void Add(Book book);

        void Delete(Book book);

        void SaveChanges();
    }
}
