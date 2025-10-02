using Microsoft.AspNetCore.Mvc;
using FeiraAPI.Models;
using FeiraAPI.Repositories;

namespace FeiraAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VisitaController : ControllerBase
    {
        private readonly IVisitaRepository _repository;
        private readonly IProjetoRepository _projetoRepository;

        public VisitaController(IVisitaRepository repository, IProjetoRepository projetoRepository)
        {
            _repository = repository;
            _projetoRepository = projetoRepository;
        }

        // c) POST - registrar visita
        [HttpPost]
        public IActionResult Post([FromBody] Visita visita)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!_projetoRepository.ExisteProjetoComNumero(visita.NumeroProjeto))
                return BadRequest("Número de projeto não encontrado!");

            _repository.Registrar(visita);
            return Ok("Visita registrada com sucesso!");
        }

        // d) GET - listar visitas de um projeto
        [HttpGet("{numeroProjeto}")]
        public IActionResult Get(int numeroProjeto)
        {
            return Ok(_repository.ListarPorProjeto(numeroProjeto));
        }
    }
}
