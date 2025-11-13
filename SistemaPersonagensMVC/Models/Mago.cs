namespace SistemaPersonagensMVC.Models
{
    public class Mago : Personagem
    {
        public Mago() {}

        public Mago(string NomeConstrutor, int NivelConstrutor) : base(NomeConstrutor, NivelConstrutor) {}

        public override double CalcularPoder()
        {
            return Poder = (Nivel * 8) + 20;
        }
    }
}