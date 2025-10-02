using FeiraAPI.Models;

namespace FeiraAPI.Repositories
{
    public class VisitaRepository : IVisitaRepository
    {
        private readonly List<Visita> _visitas = new();

        public void Registrar(Visita visita)
        {
            _visitas.Add(visita);
        }

        public IEnumerable<Visita> ListarPorProjeto(int numeroProjeto)
        {
            return _visitas.Where(v => v.NumeroProjeto == numeroProjeto);
        }
    }
}
