using WebStore.Interfaces;
using WebStore.Data;

namespace WebStore.Repository;

public class Repository<T> : IRepository<T> where T : class
{
    DataContext context = new DataContext();
    
    public void create(T entity)
    {
        context.Set<T>().Add(entity);
    }

    public void update(T entity)
    {
        context.Set<T>().Update(entity);
    }

    public void delete(T entity)
    {
        context.Set<T>().Remove(entity);
    }
    
    public IEnumerable<T> read()
    {
        
        return context.Set<T>().ToList();
    }
}