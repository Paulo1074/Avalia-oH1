using FeiraAPI.Models;

namespace FeiraAPI.Repositories
{
    public class ProjetoRepository : IProjetoRepository
    {
        private readonly List<Projeto> _projetos = new();

        public void Adicionar(Projeto projeto)
        {
            _projetos.Add(projeto);
        }

        public IEnumerable<Projeto> ListarTodos()
        {
            return _projetos;
        }

        public bool ExisteProjetoComNumero(int numeroProjeto)
        {
            return _projetos.Any(p => p.NumeroProjeto == numeroProjeto);
        }
    }
}
