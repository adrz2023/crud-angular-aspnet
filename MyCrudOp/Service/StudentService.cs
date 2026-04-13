using System.Collections.Generic;
using MyCrudOp.Models;

namespace MyCrudOp.Service;

public class StudentService
{
    public List<Student> GetStudent()
    {
        return new List<Student>
        {
            new Student { Id = 1, Name = "adrish", Age = 24 },
            new Student { Id = 2, Name = "rajesh", Age = 24 }
        };
    }
}
