using Microsoft.EntityFrameworkCore;

namespace TarefasAPI.Data
{
    public class TarefasApiContext : DbContext
    {
        public TarefasApiContext(DbContextOptions<TarefasApiContext> opt) : base(opt)
        {

        }
        //Ao colocar DbSet inves de list, por DbSet ser da biblioteca Entity ele ja vai conhecer automaticamente
        //Sabendo que e uma tabela do banco de dados
        public DbSet<Categoria> Categorias { get; set; }

        public DbSet<Tarefa> Tarefas { get; set; }

        ////override diz que o metodo ja existe mas que eu quero criar sobrepondo ele para essa classe
        // protected override void OnModelCreating(ModelBuilder modelo)
        // {
        //     base.OnModelCreating(modelo);
        // }

    }
}