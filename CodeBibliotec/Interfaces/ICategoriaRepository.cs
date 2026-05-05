using CodeBibliotec.Domains;

namespace CodeBibliotec.Interfaces
{
    public interface ICategoriaRepository
    {
        Task<Categorium> CadastrarCategoriaAsync(Categorium categorium);
        Task<Categorium> ObterCategoriaPorIdAsync(int id);
        Task<List<Categorium>> ObterTodasCategoriasAsync();
    }
}
