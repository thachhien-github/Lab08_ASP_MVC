using Lab08_ASP_MVC.Models;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace Lab08_ASP_MVC.Data;

public class InMemoryProductRepository : IProductRepository
{
    private readonly ConcurrentDictionary<int, Product> _store = new();
    private int _nextId = 1;

    public InMemoryProductRepository()
    {
        // sample data
        Add(new Product { Name = "Phone", Price = 799.99m });
        Add(new Product { Name = "Laptop", Price = 1299.50m });
    }

    public Product Add(Product product)
    {
        var id = System.Threading.Interlocked.Increment(ref _nextId);
        product.Id = id;
        _store[product.Id] = product;
        return product;
    }

    public bool Delete(int id) => _store.TryRemove(id, out _);

    public Product? Get(int id) => _store.TryGetValue(id, out var p) ? p : null;

    public IEnumerable<Product> GetAll() => _store.Values.OrderBy(p => p.Id);

    public bool Update(int id, Product product)
    {
        if (!_store.ContainsKey(id)) return false;
        product.Id = id;
        _store[id] = product;
        return true;
    }
}
