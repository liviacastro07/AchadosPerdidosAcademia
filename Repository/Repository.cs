using AchadosPerdidos.Data;

namespace AchadosPerdidos.Repository;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly AppDbContext _context;

    public Repository(AppDbContext context) => _context = context;

    public IQueryable<T> BuscarTodos() => _context.Set<T>();

    public void Adicionar(T entidade) => _context.Set<T>().Add(entidade);

    public void Excluir(T entidade) => _context.Set<T>().Remove(entidade);

    public Task SalvarAsync() => _context.SaveChangesAsync();
}
