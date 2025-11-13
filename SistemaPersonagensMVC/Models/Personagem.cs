using System.ComponentModel.DataAnnotations;

namespace SistemaPersonagensMVC.Models
{
    public abstract class Personagem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nome { get; set; } = string.Empty;

        [Range(0, 200)]
        public int Nivel { get; set; }

        public int Poder { get; set; } 

        public Personagem () {}

        public Personagem(string NomeConstrutor, int NivelConstrutor)
        {
            Nome = NomeConstrutor;
            Nivel = NivelConstrutor;
        }

        public abstract double CalcularPoder();

        public void ExibirStatus()
        {
            Console.WriteLine("*********Status**********");
            Console.WriteLine($"Nome: {Nome}");
            Console.WriteLine($"Nivel: {Nivel}");
            Console.WriteLine($"Poder: {Poder}");
        }
    }
}