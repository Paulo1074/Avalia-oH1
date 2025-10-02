using FeiraAPI.Models;

namespace FeiraAPI.Repositories
{
    public interface IProjetoRepository
    {
        void Adicionar(Projeto projeto);
        IEnumerable<Projeto> ListarTodos();
        bool ExisteProjetoComNumero(int numeroProjeto);
    }
}

