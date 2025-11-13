using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaPersonagensMVC.Data;
using SistemaPersonagensMVC.Models;

namespace SistemaPersonagensMVC.Data
{
    public class PersonagemController : Controller
    {
        private readonly AppDbContext _context; //_context eh a classe de dbcontext        
        public PersonagemController(AppDbContext contextConstrutor)
        {
            _context = contextConstrutor;
        }

        // Listar 
        public async Task<IActionResult> Index()
        {
            var lista = await _context.TabelaPersonagem.ToListAsync();
            return View(lista);
        }

        [HttpGet]
        public IActionResult Criar() => View();

        [HttpPost] //vai ser tipo um insert
        public async Task<IActionResult> Criar(string NomeConstrutor, int NivelConstrutor, string TipoPersonagem)
        {
            Personagem? novoPersonagem = null; 

            if(TipoPersonagem == "Guerreiro")
            {
                novoPersonagem = new Guerreiro(NomeConstrutor, NivelConstrutor);
            }
            else if(TipoPersonagem == "Mago")
            {
                novoPersonagem= new Mago(NomeConstrutor, NivelConstrutor);
            }
            else
            {
                return BadRequest("Tipo de Personagem invalido!");
            }

            _context.TabelaPersonagem.Add(novoPersonagem);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        //Excluir 
        public async Task<IActionResult> Deletar(int id)
        {
            var Personagem = await _context.TabelaPersonagem.FindAsync(id);

            if(Personagem == null) return NotFound(); // registro nao encontrado

            _context.TabelaPersonagem.Remove(Personagem);

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}