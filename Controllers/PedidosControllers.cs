using Microsoft.AspNetCore.Mvc;
using NikeStoreApi.Data;
using NikeStoreApi.Models;

[ApiController]
[Route("api/[controller]")]
public class PedidosController : ControllerBase
{
    private readonly AppDbContext _context;

    public PedidosController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public IActionResult Criar(Pedido pedido)
    {
        var produto = _context.Produtos.FirstOrDefault(p => p.Id == pedido.ProdutoId);

        if (produto == null)
            return NotFound();

        if (produto.QuantidadeEstoque < pedido.QuantidadeItens)
            return Conflict("Estoque insuficiente para este modelo.");

        produto.QuantidadeEstoque -= pedido.QuantidadeItens;

        pedido.DataPedido = DateTime.Now;

        _context.Pedidos.Add(pedido);
        _context.SaveChanges();

        if (produto.Nome.Contains("Air Jordan"))
            Console.WriteLine("Alerta de Hype: Um Air Jordan acaba de ser vendido!");

        return Ok(pedido);
    }

    [HttpGet]
    public IActionResult Get()
    {
        var lista = _context.Pedidos.Select(p => new
        {
            p.Id,
            Produto = _context.Produtos.First(x => x.Id == p.ProdutoId).Nome,
            Cliente = _context.Clientes.First(x => x.Id == p.ClienteId).NomeCompleto,
            p.DataPedido,
            p.QuantidadeItens
        });

        return Ok(lista);
    }
}