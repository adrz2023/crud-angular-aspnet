
using System.Collections.Generic;
using System.Linq;
using System.Collections.Generic;
using System.Linq;
using MyCrudOp.Data;
using MyCrudOp.Models;

namespace MyCrudOp.Repository;


public class MobileRepository : IMobileRepository
{
    private readonly AppDbContext _context;

    public MobileRepository(AppDbContext context)
    {
        _context = context;
    }

    public void Add(Mobile mobile)
    {
        _context.Mobiles.Add(mobile);
        _context.SaveChanges();
    }
    public void Delete(Mobile mobile)
    {
       _context.Mobiles.Remove(mobile);
        _context.SaveChanges();
    }

    public List<Mobile> GetAll()
    {
        return _context.Mobiles.ToList();
    }

    public Mobile GetById(int id)
    {
        return _context.Mobiles.Find(id)!;
    }

    public void Update(Mobile mobile)
    {
        _context.Mobiles.Update(mobile);
        _context.SaveChanges();
    }
}