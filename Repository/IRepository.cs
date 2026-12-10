namespace AchadosPerdidos.Repository;

public interface IRepository<T> where T : class
{
    IQueryable<T> BuscarTodos();
    void Adicionar(T entidade);
    void Excluir(T entidade);
    Task SalvarAsync();
}
