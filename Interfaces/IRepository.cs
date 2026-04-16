namespace WebStore.Interfaces;

public interface IRepository<T> where T : class
{
    public void create(T entity);
    public void update(T entity);
    public void delete(T entity);
    public IEnumerable<T> read();


}