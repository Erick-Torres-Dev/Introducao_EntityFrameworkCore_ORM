public class Tarefa
{
    public int Id { get; set; }
    public required string Nome { get; set; }
    public required string Descricao { get; set; }
    public bool Concluida { get; set; }

    //Aqui eu digo pra tarefa que ela vai ter uma categoria
    public required Categoria Categoria { get; set; }
    public int CategoriaId { get; set; }

}