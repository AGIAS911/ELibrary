using BookLibrary.Domain.Entities;
using BookLibrary.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLibrary.Domain.Interfaces;

public interface IPublisher
{
    OpStatus Add(Publisher publisher);
    OpStatus Update(Publisher publisher);
    OpStatus Delete(Guid id);
    Publisher GetById(Guid id);
    List<Publisher> GetAll();
}
