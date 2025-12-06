using Microsoft.AspNetCore.Mvc;
using Repository_UnitOfWork_Dapper.Data;
using Repository_UnitOfWork_Dapper.Models;
using Repository_UnitOfWork_Dapper.Repositories.Interfaces;

namespace Repository_UnitOfWork_Dapper.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IUnitOfWork _uow;

        public ProductsController(IUnitOfWork uow)
        {
            _uow = uow;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _uow.Products.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var product = await _uow.Products.GetByIdAsync(id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        [HttpPost]
        public async Task<IActionResult> Add(Product product)
        {
            await _uow.Products.AddAsync(product);
            return Ok("Added");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _uow.Products.DeleteAsync(id);
            return Ok("Deleted");
        }
    }
}
