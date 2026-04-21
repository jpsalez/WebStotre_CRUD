using WebStore.Interfaces;
using WebStore.Models;
using WebStore.Repository;

namespace WebStore.Services;

public class ClientService : IRepository<Client>
{
    public Repository<Client> repository { get; set; }

    public ClientService(Repository<Client> _repo)
    {
        repository = _repo;
    }


    public void create(Client client)
    {
        if (client == null)
            return;

        repository.create(client);
    }

    public void update(Client client)
    {

        var clientBd = repository.read().Where(c => c.Id == client.Id).FirstOrDefault();
        
        if (clientBd == null)
            return;
        
        if (client.Id != clientBd.Id)
        {
            throw new Exception("invalid update");
        }

        repository.update(client);
    }

    public void delete(Client client)
    {
        var clientBd = repository.read().Where(c => c.Id == client.Id).FirstOrDefault();
        
        if (clientBd == null)
            return;
        
        if (client.Id != clientBd.Id)
        {
            throw new Exception("invalid update");
            return;
        }

        repository.delete(client);
    }

    public IEnumerable<Client> read()
    {
        return repository.read();
    }
}