namespace SistemaPersonagensMVC.Models
{
    public class Guerreiro : Personagem
    {
        public Guerreiro () {}

        public Guerreiro(string NomeConstrutor, int NivelConstrutor) : base(NomeConstrutor, NivelConstrutor) {}

        public override double CalcularPoder()
        {
            return Poder = Nivel * 10; 
        }
    }
}