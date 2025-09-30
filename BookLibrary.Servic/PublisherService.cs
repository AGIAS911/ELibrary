using BookLibrary.Domain.Entities;
using BookLibrary.Domain.Enums;
using BookLibrary.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLibrary.Servic;

public class PublisherService : IPublisher

{
    private static List<Publisher> _publisherList;

    public PublisherService()
    {
        if (_publisherList == null)
            _publisherList = new List<Publisher>(); 

    }
    public OpStatus Add(Publisher publisher)
    {
      
            
            var isDoublictedNumber = _publisherList.Any(q => q.PhoneNumber == publisher.PhoneNumber && q.Name != publisher.Name);
            if (isDoublictedNumber)
                return OpStatus.Failure;
            _publisherList.Add(publisher);  
            return OpStatus.Success;

          
    }

    

    public OpStatus Delete(Guid id)
    {
        try
        {
            var publisher = _publisherList.Where(p => p.Id == id).FirstOrDefault();//return all record (one object one book)
            if (publisher == null)
                return OpStatus.NotFound;
            _publisherList.Remove(publisher);// physical delete
        //    publisher.IsDeleted = true;// logcial delete
            return OpStatus.Success;
        }
        catch (Exception)
        {

            return OpStatus.Failure;
        }
    }

    public List<Publisher> GetAll()
    {
        return _publisherList.Where(q => q.IsDeleted==false).ToList();
    }

    public Publisher GetById(Guid id)
    {
        var publisher= _publisherList.Where(q => q.Id == id&&!q.IsDeleted).FirstOrDefault();
        return publisher;
    }

    public OpStatus Update(Publisher publisher)
    {
        var existPublisher = _publisherList.Where(q => q.Id == publisher.Id && !q.IsDeleted).FirstOrDefault();
        if (existPublisher == null)
            return OpStatus.NotFound;
        existPublisher.Address = publisher.Address;
        existPublisher.Name = publisher.Name;
        existPublisher.Email = publisher.Email;
        existPublisher.PhoneNumber = publisher.PhoneNumber;
       
      
        return OpStatus.Success;
    }

   
}
