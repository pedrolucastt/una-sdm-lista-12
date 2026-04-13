using Microsoft.AspNetCore.Mvc;
using NikeStoreApi.Data;
using NikeStoreApi.Models;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly AppDbContext _context;

    public ClientesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public IActionResult Criar(Cliente cliente)
    {
        _context.Clientes.Add(cliente);
        _context.SaveChanges();

        return Ok(cliente);
    }

    [HttpGet]
    public IActionResult Get() => Ok(_context.Clientes.ToList());
}