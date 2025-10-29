using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CandidatosService.Data;
using CandidatosService.Models;

namespace CandidatosService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CandidatosController : ControllerBase
    {
        private readonly CandidatosContext _context;

        public CandidatosController(CandidatosContext context)
        {
            _context = context;
        }

        // GET: api/Candidatos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Candidato>>> GetCandidatos()
        {
            return await _context.Candidatos.ToListAsync();
        }

        // GET: api/Candidatos/5
        [HttpGet("{codigo}")]
        public async Task<ActionResult<Candidato>> GetCandidato(string codigo)
        {
            var candidato = await _context.Candidatos.FindAsync(codigo);

            if (candidato == null)
            {
                return NotFound();
            }

            return candidato;
        }

        // POST: api/Candidatos
        [HttpPost]
        public async Task<ActionResult<Candidato>> PostCandidato(Candidato candidato)
        {
            // Si ya existe, evitar duplicados
            var existe = await _context.Candidatos.AnyAsync(c => c.Codigo == candidato.Codigo);
            if (existe)
            {
                return Conflict($"Ya existe un candidato con el código {candidato.Codigo}");
            }

            _context.Candidatos.Add(candidato);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCandidato), new { codigo = candidato.Codigo }, candidato);
        }

        // PUT: api/Candidatos/5
        [HttpPut("{codigo}")]
        public async Task<IActionResult> PutCandidato(string codigo, Candidato candidato)
        {
            if (codigo != candidato.Codigo)
            {
                return BadRequest("El código del candidato no coincide.");
            }

            _context.Entry(candidato).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Candidatos.Any(e => e.Codigo == codigo))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }
    }
}


