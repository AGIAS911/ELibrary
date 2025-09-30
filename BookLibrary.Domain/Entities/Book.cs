using BookLibrary.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLibrary.Domain.Entities;

public class Book:BaseEntity
{
    public string Title { get; set; }

    public User Publisher { get; set; }
    public string Description { get; set; }
    public string Author { get; set; }
    public string ISBN { get; set; }
    public DateTime PublishedDate { get; set; }
    public int PageCount { get; set; }

    public Language Language { get; set; } = Language.EN;



}
