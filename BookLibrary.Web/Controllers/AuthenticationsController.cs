using BookLibrary.Domain.Dtos.User;
using BookLibrary.Domain.Entities;
using BookLibrary.Domain.Enums;
using BookLibrary.Domain.Interfaces;
using BookLibrary.Infrastructure;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace BookLibrary.Web.Controllers;

public class AuthenticationsController : Controller
{
    private readonly IUser _users;

    public AuthenticationsController(IUser users)
    {
        _users = users;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult LoginReq(LoginRequst login)
    {
        var result=_users.Login(login);
        if (result)
        {   //cookise or jwt token or seesion stroge 

            var user = _users.GetById(login.Id);
            HttpContext.Session.SetString("UserName", user.UserName);
            HttpContext.Session.SetString("Email", user.Email);
            HttpContext.Session.SetString("ID", user.Id.ToString());

           
            return RedirectToAction("Dashboard","Book");
         
        }
        else
        {
            //redirect=> new requests so never display the viewbag here we can use TempData
            //view the same request  we can use view bag
            ViewBag.Error = " Wrong User name or Password";
            return View("Login");
        }


    }

    [HttpGet]
    public IActionResult Register()
    {


        return View();
    }

    [HttpPost]
    public IActionResult RegisterReq(RegisterRequest register)
    {
        register.Password =Encryption.Hash(register.Password);
        var result = register.Adapt<User>();
        var isVaild = _users.ValidRegister(register);
        if (isVaild== RegisterStatus.UserNameExist) {
             ViewBag.UserNameError = "User name already exist";
            return View("Register");
        }

        if (isVaild == RegisterStatus.EmailExist)
        {
            ViewBag.EmailError = "Email already exist";
            return View("Register");
        }

        _users.Add(result);

        return Redirect("Login");

        
    }
}
