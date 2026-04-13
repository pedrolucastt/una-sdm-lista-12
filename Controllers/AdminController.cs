using Microsoft.AspNetCore.Mvc;
using NikeStoreApi.Data;
using System.Linq;

namespace NikeStoreApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("balanco")]
        public IActionResult Balanco()
        {
            var faturamento = _context.Pedidos
                .Select(p => p.QuantidadeItens *
                    _context.Produtos.First(x => x.Id == p.ProdutoId).Preco)
                .Sum();

            var zerados = _context.Produtos
                .Count(p => p.QuantidadeEstoque == 0);

            return Ok(new
            {
                FaturamentoTotal = faturamento,
                GiroEstoque = zerados
            });
        }
    }
}