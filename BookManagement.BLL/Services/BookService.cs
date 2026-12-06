using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using BookManagement.BLL.DTOs;
using BookManagement.DAL.Repositories;
using Models = BookManagement.DAL.Models;

namespace BookManagement.BLL.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _repository;
        private readonly IMapper _mapper;

        public BookService(
            IBookRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public IEnumerable<BookResponseDTO> GetAll()
        {
            var books = _repository.GetAll();

            return _mapper.Map<IEnumerable<BookResponseDTO>>(books);
        }

        public BookResponseDTO? GetById(int id)
        {
            var book = _repository.GetById(id);

            if (book == null)
                return null;

            return _mapper.Map<BookResponseDTO>(book);
        }

        public BookResponseDTO Add(BookRequestDTO request)
        {
            if (request.Quantity < 0)
                throw new ArgumentException(
                    "Quantity cannot be negative.");

            var book = _mapper.Map<Models.Book>(request);

            book.IsAvailable = book.Quantity > 0;

            _repository.Add(book);
            _repository.SaveChanges();

            return _mapper.Map<BookResponseDTO>(book);
        }

        public bool Update(int id, BookRequestDTO request)
        {
            var book = _repository.GetById(id);

            if (book == null)
                return false;

            if (request.Quantity < 0)
                throw new ArgumentException(
                    "Quantity cannot be negative.");

            _mapper.Map(request, book);

            book.IsAvailable = book.Quantity > 0;

            _repository.SaveChanges();

            return true;
        }

        public bool Delete(int id)
        {
            var book = _repository.GetById(id);

            if (book == null)
                return false;

            _repository.Delete(book);
            _repository.SaveChanges();

            return true;
        }
    }
}
