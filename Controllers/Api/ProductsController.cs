using Lab08_ASP_MVC.Data;
using Lab08_ASP_MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab08_ASP_MVC.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _repo;

    public ProductsController(IProductRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Product>> GetAll() => Ok(_repo.GetAll());

    [HttpGet("{id}")]
    public ActionResult<Product> Get(int id)
    {
        var p = _repo.Get(id);
        return p is null ? NotFound() : Ok(p);
    }

    [HttpPost]
    public ActionResult<Product> Create(Product product)
    {
        var created = _repo.Add(product);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Product product)
    {
        if (!_repo.Update(id, product)) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        if (!_repo.Delete(id)) return NotFound();
        return NoContent();
    }
}
