using BookLibrary.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLibrary.Domain.Dtos.Book;

public class DashboardDetails
{
    public List<BookListRes> Books { get; set; }= new List<BookListRes>();
    public List<Publisher> Publishers { get; set; } = new List<Publisher>();    
}
