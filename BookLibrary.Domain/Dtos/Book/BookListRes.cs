using BookLibrary.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLibrary.Domain.Dtos.Book;

public class BookListRes
{
   public bool IsDeleted { get; set; }
    public string Title { get; set; }
    public Guid Id { get; set; }
    public string Author { get; set; }
    public string ISBN { get; set; }

}
