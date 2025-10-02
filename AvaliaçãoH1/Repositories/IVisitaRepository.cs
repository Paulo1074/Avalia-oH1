using FeiraAPI.Models;

namespace FeiraAPI.Repositories
{
    public interface IVisitaRepository
    {
        void Registrar(Visita visita);
        IEnumerable<Visita> ListarPorProjeto(int numeroProjeto);
    }
}
