using BookLibrary.Domain.Dtos.User;
using BookLibrary.Domain.Entities;
using BookLibrary.Domain.Enums;
using BookLibrary.Domain.Interfaces;
using BookLibrary.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary.Servic;


public class UserService : IUser
{

    private readonly LibraryDbContext _usersdb;
    public UserService(LibraryDbContext users)
    {


        _usersdb = users;
    }

    public OpStatus Add(User user)
    {


        var isDoublictedUserName = _usersdb.Users.Any(q => q.UserName == user.UserName);
        if (isDoublictedUserName)
            return OpStatus.AlreadyExixt;
        _usersdb.Add(user);
        _usersdb.SaveChanges();
        return OpStatus.Success;
    }

    public OpStatus Delete(Guid id)
    {
        throw new NotImplementedException();
    }

    public List<User> GetAll()
    {
        return
            _usersdb.Users.Where(q => q.IsDeleted == false).ToList();
    }

    public User GetById(Guid id)
    {
        return
            _usersdb.Users.FirstOrDefault(q => q.Id == id);
    }

    public OpStatus Update(User user)
    {
        throw new NotImplementedException();
    }

    public bool Login(LoginRequst requst)
    {



        var user = _usersdb.Users.Where(q =>
        q.UserName == requst.UserName).FirstOrDefault();
        if (user == null)
            return false;

        var isValid = Encryption.Verify(requst.Password, user.Password);
        if (isValid)
        {
            requst.Id = user.Id;
            return true;

        }
        else
            return false;
    }

    public RegisterStatus ValidRegister(RegisterRequest register)
    {
        var userExist=_usersdb.Users.Any(q=>q.UserName == register.UserName);
        var emailExist=_usersdb.Users.Any(q=>q.Email==register.Email);

        if (userExist)
            return RegisterStatus.UserNameExist;
        if (emailExist)
            return RegisterStatus.EmailExist;
        return RegisterStatus.Success;
        
    }
}
