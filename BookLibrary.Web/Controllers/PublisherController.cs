using BookLibrary.Domain.Entities;
using BookLibrary.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;



namespace BookLibrary.Web.Controllers;

public class PublisherController : Controller
{
    private readonly IPublisher _publisher;

    public PublisherController(IPublisher publisher)
    {
        _publisher = publisher;
        
    }
    [HttpGet]
    public IActionResult Index()
    {
        //var publishers = _publisher.GetAll();
        //return RedirectToAction("Dashboard","Book", publishers);

        //var publishers = _publisher.GetAll();

        return View();
    }
    //[HttpPost]
    //public IActionResult AddPublisherReq(Publisher publisher)
    //{
    //    _publisher.Add(publisher);
    //    ViewBag.Publisher = _publisher;

    //    return RedirectToAction("Dashboard", "Book", ViewBag.Publisher);
    //}
    //[HttpGet]
    //public IActionResult AddPublisher()
    //{

    //    return View();
    //}

}
