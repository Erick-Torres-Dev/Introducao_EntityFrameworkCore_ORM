using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using TarefasAPI.Data;

namespace TarefasAPI.Repositories;

public class CategoriaRepository
{
    private readonly TarefasApiContext _contexto;
    public CategoriaRepository(TarefasApiContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<ActionResult<List<Categoria>>> ListarAsy()
    {
        List<Categoria> retorno = await _contexto.Categorias.ToListAsync();
        return retorno;
    }

    public async Task<Categoria> IncluirAsync(Categoria categoria)
    {
        EntityEntry<Categoria> retorno = await _contexto.Categorias.AddAsync(categoria);
        await _contexto.SaveChangesAsync();
        return retorno.Entity;
    }
    public async Task<List<Categoria>> ListarAsync()
    {
        return await _contexto.Categorias.ToListAsync();
    }

    public async Task AlterarAsync(int id, Categoria categoria)
    {
        Categoria? registroNoBanco = await ObterPorId(id);

        if (registroNoBanco is null)
            throw new KeyNotFoundException("Registro nao existe no banco.");

        _contexto.Entry(registroNoBanco).CurrentValues.SetValues(categoria);

        await _contexto.SaveChangesAsync();

    }


    public async Task<Categoria?> ObterPorId(int id)
    {
        Categoria? retorno = await _contexto.Categorias.FindAsync(id);
        return retorno;


    }

    internal async Task ExcluirAsync(int id)
    {
        Categoria? registroNoBanco = await ObterPorId(id);
        if (registroNoBanco is null)
            throw new KeyNotFoundException("Registro nao existe no banco");

        _contexto.Categorias.Remove(registroNoBanco);

        await _contexto.SaveChangesAsync();
    }

}
