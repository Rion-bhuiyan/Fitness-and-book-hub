using ConsoleApp1.Factories;
using ConsoleApp1.Model;
using ConsoleApp1.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.DITest
{
    public class TestClass
    { 
        IRepoFactory factory; //object create
        public TestClass(IRepoFactory factory)
        {

            this.factory = factory;
        }
        public void Run()
        {
            IRepo<Category> repoC = factory.CreateRepo<Category>();
            repoC.AddRange(new Category[]
            {
                new Category {Id=1,Name="Shirt"},
                new Category {Id = 2,Name="Shoes"},
                new Category {Id = 3,Name="Watch"},
                new Category {Id = 4,Name="Bag"},
                new Category {Id = 5,Name="Cap"}




            });
            //Get All
            Console.WriteLine("===========Get All=============");
            repoC.GetAll().OrderBy(x => x.Id).ToList()
                .ForEach(c => Console.WriteLine($"ID:{c.Id},Name:{c.Name}"));

            //Get by Id
            Console.WriteLine("===========GetByID=============");
            var cat = repoC.Get(3);
            Console.WriteLine($"ID:{cat.Id},Name:{cat.Name}");
            //update
            Console.WriteLine("===========Update=============");
            cat.Name = "pant";
            repoC.Update(cat);
            repoC.GetAll().OrderBy(x => x.Id).ToList()
                  .ForEach(c => Console.WriteLine($"ID:{c.Id},Name:{c.Name}"));
            //Delete
            Console.WriteLine();
            Console.WriteLine("===========Delete=============");
            repoC.Delete(3);
            repoC.GetAll().OrderBy(x => x.Id).ToList()
                 .ForEach(c => Console.WriteLine($"ID:{c.Id},Name:{c.Name}"));

            Console.WriteLine();
            Console.WriteLine("==============Add==============");
            IRepo<Product> repop = factory.CreateRepo<Product>();
            repop.AddRange(new Product[]
                {
                    new Product{Id=1,Name="ZaraCasualShirt",Price=1890.00M,Stock=25,CategoryId=1},
                    new Product{Id=2,Name="LevisDenimPant",Price=2550.00M,Stock=18,CategoryId=2},
                    new Product{Id=3,Name="NikeSportsCap",Price=950.00M,Stock=40,CategoryId=4},
                    new Product {Id=4,Name="AdidasRunningShoes",Price=6200.00M,Stock=12,CategoryId=5},
                    


                }
                );

            //Get All
            Console.WriteLine("==============Product===============");
            Console.WriteLine("=================Get All==================");
            repop.GetAll().ToList().ForEach(p => Console.WriteLine($"id:{p.Name},Name:{p.Name},price:{p.Price},Stock:{p.Stock}"));
        }
    }
}
