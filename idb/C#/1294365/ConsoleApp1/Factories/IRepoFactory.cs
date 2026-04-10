using ConsoleApp1.Model;
using ConsoleApp1.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Factories
{
    public interface IRepoFactory
    {
        IRepo<T> CreateRepo<T>() where T : BaseEntity;
    }
}
