using BookLibrary.Domain.Dtos.Book;
using BookLibrary.Domain.Entities;
using BookLibrary.Domain.Enums;
using BookLibrary.Domain.Interfaces;

namespace BookLibrary.Servic;

public class BookServic : IBook
{
    private static List<Book> _books;

    public BookServic()
    {
        if (_books == null)
            _books = new List<Book>();
    }

    /// <summary>
    ///     This method adds a new  book to the collection after validating details
    /// </summary>
    /// <param name="book"> set book object</param>
    /// <returns></returns>
    public OpStatus Add(Book book)
    {
        try
        {
            CheckBookDetials(book);

            var isBookExist = _books.Any(p => p.ISBN == book.ISBN);
            if (isBookExist)
                return OpStatus.AlreadyExixt;
            _books.Add(book);
            return OpStatus.Success;
        }
        catch (Exception)
        {
            return OpStatus.Failure;

        }

    }


    /// <summary>
    ///  This method delete a new  book from the collection based on its ID
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public OpStatus Delete(Guid id)
    {
        try
        {
            var book = _books.Where(p => p.Id == id).FirstOrDefault();//return all record (one object one book)
            if (book == null)
                return OpStatus.NotFound;
             _books.Remove(book); //physical delete
           // book.IsDeleted = true;// logcial delete
            return OpStatus.Success;
        }
        catch (Exception)
        {

            return OpStatus.Failure;
        }


    }


    public List<BookListRes> GetAll()
    {

        //return _books.Where(q => !q.IsDeleted)
        //    .Select(b => new BookListRes()//projection
        //    {
        //        Id=b.Id,
        //        Author = b.Author,
        //        ISBN = b.ISBN,
        //        Title= b.Title
                
               
        //    })
        //    .ToList();    
        return _books
            .Select(b => new BookListRes()//projection
            {
                Id=b.Id,
                Author = b.Author,
                ISBN = b.ISBN,
                Title= b.Title,
                IsDeleted=b.IsDeleted
                
               
            })
            .ToList();    
    }

    public Book GetById(Guid id)
    {

        var book = _books.Where(q => q.Id == id && q.IsDeleted == false).FirstOrDefault();
        if (book == null)
            return new Book();

        return book;
    }


    public OpStatus Update(Book book)
    {
        var existBook = _books.Where(q => q.Id == book.Id && !q.IsDeleted).FirstOrDefault();
        if (existBook == null)
            return OpStatus.NotFound;
        existBook.ISBN = book.ISBN;
        existBook.Author = book.Author;
        existBook.Description = book.Description;
        existBook.PageCount = book.PageCount;
        existBook.Publisher = book.Publisher;
        existBook.PublishedDate = book.PublishedDate;
        existBook.Language = book.Language;
        existBook.Title = book.Title;
        return OpStatus.Success;


    }

    private void CheckBookDetials(Book book)
    {


        if (string.IsNullOrEmpty(book.Title))
            throw new ArgumentException("Tiltl conot be null or empty");

        if (string.IsNullOrEmpty(book.Author))
            throw new ArgumentException("Author conot be null or empty");

        if (string.IsNullOrEmpty(book.ISBN))
            throw new ArgumentException("ISBN conot be null or empty");

        if (book.PublishedDate > DateTime.Now)
            throw new ArgumentException("not valid date");

        if (book.PageCount <= 0)
            throw new ArgumentException("not valid count pages");


        //if (book.Publisher == null || string.IsNullOrEmpty(book.Publisher.Name))
        //    throw new ArgumentException("not valid publiser info");








    }
}
