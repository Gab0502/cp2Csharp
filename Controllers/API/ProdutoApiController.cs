using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutoApiController : ControllerBase
    {
        private readonly FarmaciaDbContext _context;

        public ProdutoApiController(FarmaciaDbContext context)
        {
            _context = context;
        }

        // GET: api/ProdutoApi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Produto>>> GetProdutos()
        {
            return await _context.Produtos.Where(p => p.Ativo).ToListAsync();
        }

        // GET: api/ProdutoApi/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Produto>> GetProduto(int id)
        {
            var produto = await _context.Produtos.FindAsync(id);

            if (produto == null)
            {
                return NotFound();
            }

            return produto;
        }

        // POST: api/ProdutoApi
        [HttpPost]
        public async Task<ActionResult<Produto>> PostProduto(Produto produto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validações de negócio
            if (produto.DataValidade.HasValue && produto.DataValidade.Value < DateTime.Now)
            {
                return BadRequest(new { message = "Produto com validade vencida não pode ser cadastrado" });
            }

            produto.DataCadastro = DateTime.Now;
            _context.Produtos.Add(produto);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProduto), new { id = produto.Id }, produto);
        }

        // PUT: api/ProdutoApi/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProduto(int id, Produto produto)
        {
            if (id != produto.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validações de negócio
            if (produto.DataValidade.HasValue && produto.DataValidade.Value < DateTime.Now)
            {
                return BadRequest(new { message = "Produto com validade vencida" });
            }

            _context.Entry(produto).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProdutoExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/ProdutoApi/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduto(int id)
        {
            var produto = await _context.Produtos.FindAsync(id);
            if (produto == null)
            {
                return NotFound();
            }

            // Soft delete
            produto.Ativo = false;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // POST: api/ProdutoApi/ValidarVenda/5
        [HttpPost("ValidarVenda/{id}")]
        public async Task<ActionResult<bool>> ValidarVenda(int id, [FromBody] int quantidade)
        {
            var produto = await _context.Produtos.FindAsync(id);

            if (produto == null)
            {
                return NotFound();
            }

            if (produto.QuantidadeEstoque < quantidade)
            {
                return BadRequest(new { message = "Estoque insuficiente" });
            }

            if (produto.DataValidade.HasValue && produto.DataValidade.Value < DateTime.Now)
            {
                return BadRequest(new { message = "Produto com validade vencida" });
            }

            return Ok(new { valido = true, requerReceita = produto.ControladoReceita });
        }

        private bool ProdutoExists(int id)
        {
            return _context.Produtos.Any(e => e.Id == id);
        }
    }
}
