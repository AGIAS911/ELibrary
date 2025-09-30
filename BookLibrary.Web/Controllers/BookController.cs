using BookLibrary.Domain.Dtos.Book;
using BookLibrary.Domain.Entities;
using BookLibrary.Domain.Interfaces;
using BookLibrary.Servic;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace BookLibrary.Web.Controllers;

public class BookController : Controller

{
    //   private static BookServic _bookServic = new BookServic();
    private readonly IBook _bookServic;
    private readonly IPublisher _publisher;
    public BookController(IBook bookService, IPublisher publisher)
    {
        _bookServic = bookService;
        _publisher = publisher;
    }
    [HttpGet]
    public IActionResult Dashboard()
    {
        // var bookservice = new BookServic();
        // var result = _bookServic.GetAll();

        /*
        var result = new DashboardDetails();
        result.Books = _bookServic.GetAll();
        result.Publishers = _publisher.GetAll();
       */
        
     
         
        ViewBag.UserName= HttpContext.Session.GetString("UserName");
        ViewBag.ID = HttpContext.Session.GetString("ID");
        ViewBag.Email = HttpContext.Session.GetString("Email");




        return View();
    }
    [HttpGet]
    public IActionResult Add()
    {
        return View();
    }
    [HttpPost]
    public IActionResult AddBookDetails(AddBookReq requst)
    {
     //  var bookservice = new BookServic();

        //var book = new Book()
        //{
        //    Title = requst.Title,
        //    Author = requst.Author,
        //    ISBN = requst.ISBN,
        //    PageCount = requst.PageCount,
        //    PublishedDate = requst.PublishedDate,
        //    Publisher = requst.Publisher,
        //    Description = requst.Description

        //};
       var book = requst.Adapt<Book>();

        var result= _bookServic.Add(book);


        return Redirect("Dashboard");
    }

    [HttpGet]
    public IActionResult Edit(Guid id)
    {
       // var bookservice = new BookServic();
        var result= _bookServic.GetById(id);
        
        return View(result);
    }
    [HttpPost]
    public IActionResult AddBookEdit(EditBookReq requst)
    {
        //var bookservice = new BookServic();
        var book = requst.Adapt<Book>();

        var result = _bookServic.Update(book);
    
        
            return Redirect($"Edit/{requst.Id}");
        

    }
    [HttpGet]
    public IActionResult Delete(Guid id)
    {
        //var bookService = new BookServic();
        var result= _bookServic.Delete(id);
     

        return RedirectToAction("Dashboard");
    }
    [HttpPost]
    public IActionResult AddPublisherReq(Publisher publisher)
    {
        var result=_publisher.Add(publisher);
        

        return Redirect("Dashboard");
    }
    [HttpGet]
    public IActionResult AddPublisher()
    {

        return View();
    }
}
