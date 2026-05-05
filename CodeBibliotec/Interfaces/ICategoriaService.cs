using CodeBibliotec.ViewModels;


namespace CodeBibliotec.Interfaces






{
    public interface ICategoriaService
    {
        Task<CategoriaResponseDto> CadastrarCategoriaAsync(CategoriaViewModel categoriaViewModel);
        Task<CategoriaResponseDto> ObterCategoriaPorIdAsync(int id);
        Task<List<CategoriaResponseDto>> ObterTodasCategoriasAsync();
    }
}









