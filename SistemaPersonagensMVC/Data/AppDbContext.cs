using Microsoft.EntityFrameworkCore;
using SistemaPersonagensMVC.Models;

namespace SistemaPersonagensMVC.Data 
{
    public class AppDbContext : DbContext
    {
        //recebendo as opcoes de configuracao do banco 
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
        //recebe as opcoes de configuracoes do banco 
        
        //direciona a classe Veiculo para a TabelaVeiculo no Banco de dados
        public DbSet<Personagem> TabelaPersonagem { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Personagem>()
            .HasDiscriminator<string>("Tipo") // vai diferenciar por meio do tipo do curso
            .HasValue<Guerreiro>("Guerreiro") // pega a classe tecnico e e vai jogar cadastrado como Tecnico 
            .HasValue<Mago>("Mago"); 
        }
    }
}
//BAIXAR AS BIBLIOTECAS **