using Microsoft.AspNetCore.Mvc;
using NikeStoreApi.Data;
using NikeStoreApi.Models;

[ApiController]
[Route("api/[controller]")]
public class ProdutosController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProdutosController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public IActionResult Criar(Produto produto)
    {
        if (produto.Preco <= 0)
            return BadRequest("Preço inválido");

        _context.Produtos.Add(produto);
        _context.SaveChanges();

        return Ok(produto);
    }

    [HttpGet]
    public IActionResult Get() => Ok(_context.Produtos.ToList());
}