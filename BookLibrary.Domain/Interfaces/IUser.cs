using BookLibrary.Domain.Dtos.User;
using BookLibrary.Domain.Entities;
using BookLibrary.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLibrary.Domain.Interfaces;

public interface IUser
{
    OpStatus Add(User user);
    OpStatus Update(User user);
    OpStatus Delete(Guid id);
    User GetById(Guid id);
    List<User> GetAll();
    bool Login(LoginRequst requst);
    public RegisterStatus ValidRegister(RegisterRequest register);
}
