using CodeBibliotec.Interfaces;
using CodeBibliotec.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CodeBibliotec.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class CategoriaController : ControllerBase;
    public class CategoriaControllers
    {
        private readonly ICategoriaService _categoriaService;

        public CategoriaControllers(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var categorias = await _categoriaService.ObterTodasCategoriasAsync();
            return Ok(categorias);
        }

        private IActionResult Ok(List<CategoriaResponseDto> categorias)
        {
            throw new NotImplementedException();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var categoria = await _categoriaService.ObterCategoriaPorIdAsync(id);

            if (categoria == null)
                return NotFound();

            return Ok(categoria);
        }

        private IActionResult Ok(CategoriaResponseDto categoria)
        {
            throw new NotImplementedException();
        }

        private IActionResult NotFound()
        {
            throw new NotImplementedException();
        }

        [HttpPost("cadastrar")]
        public async Task<IActionResult> Post([FromBody] CategoriaViewModel categoriaViewModel)
        {
            var categoria = await _categoriaService.CadastrarCategoriaAsync(categoriaViewModel);

            return CreatedAtAction(nameof(GetById), new { id = categoria.Id }, categoria);
        }

        private IActionResult CreatedAtAction(string v, object value, CategoriaResponseDto categoria)
        {
            throw new NotImplementedException();
        }
    }
}
