using System.Collections.Generic;
using MyCrudOp.Models;

namespace MyCrudOp.Repository;

public interface IMobileRepository
{
    List<Mobile> GetAll();
    Mobile GetById(int id);
    void Add(Mobile mobile);
    void Update(Mobile mobile);
    void Delete(Mobile mobile);
}