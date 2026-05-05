using CodeBibliotec.Context;
using CodeBibliotec.Domains;
using CodeBibliotec.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CodeBibliotec.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly BibliotecContext _context;
        
        public CategoriaRepository(BibliotecContext context)
        {
            _context = context;
        }

        public async Task<Categorium> CadastrarCategoriaAsync(Categorium categorium)
        {
           

                _context.Categoria.Add(categorium);

            await _context.SaveChangesAsync();

            return categorium;
            

        }

        public async Task<Categorium> ObterCategoriaPorIdAsync(int id)
        {
            return await _context.Categoria.Include(c => c.IdCategoria).FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<List<Categorium>> ObterTodasCategoriasAsync()
        {
            return await _context.Categoria.Include(c => c.IdCadastrar).ToListAsync();
        }

    




    }
}
