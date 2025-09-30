using BookLibrary.Domain.Dtos.Book;
using BookLibrary.Domain.Entities;
using BookLibrary.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLibrary.Domain.Interfaces;

public interface IBook
{
    OpStatus Add(Book book);
    OpStatus Update(Book book);
    OpStatus Delete(Guid id);
    Book GetById(Guid id);
    List<BookListRes> GetAll();


}

