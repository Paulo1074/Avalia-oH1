using Microsoft.AspNetCore.Mvc;
using FeiraAPI.Models;
using FeiraAPI.Repositories;

namespace FeiraAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjetoController : ControllerBase
    {
        private readonly IProjetoRepository _repository;

        public ProjetoController(IProjetoRepository repository)
        {
            _repository = repository;
        }

        // a) POST - cadastrar projeto
        [HttpPost]
        public IActionResult Post([FromBody] Projeto projeto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (_repository.ExisteProjetoComNumero(projeto.NumeroProjeto))
                return BadRequest($"Já existe um projeto com o número {projeto.NumeroProjeto}.");

            _repository.Adicionar(projeto);
            return Ok("Projeto cadastrado com sucesso!");
        }

        // b) GET - listar projetos
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_repository.ListarTodos());
        }
    }
}
