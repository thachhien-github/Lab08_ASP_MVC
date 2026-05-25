using Lab08_ASP_MVC.Models;
using System.Collections.Generic;

namespace Lab08_ASP_MVC.Data;

public interface IProductRepository
{
    IEnumerable<Product> GetAll();
    Product? Get(int id);
    Product Add(Product product);
    bool Update(int id, Product product);
    bool Delete(int id);
}
