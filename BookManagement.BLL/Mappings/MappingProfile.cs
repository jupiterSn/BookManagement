using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using BookManagement.DAL.Models;
using BookManagement.BLL.DTOs;

namespace BookManagement.BLL.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Book, BookResponseDTO>();

            CreateMap<BookRequestDTO, Book>()
                .ForMember(dest => dest.Id,
                    opt => opt.Ignore())
                .ForMember(dest => dest.IsAvailable,
                    opt => opt.Ignore());
        }
    }
}