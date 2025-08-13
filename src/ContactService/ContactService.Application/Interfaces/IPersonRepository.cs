using ContactService.Domain.Entities;

namespace ContactService.Application.Interfaces
{
    public interface IPersonRepository: IGenericRepository<Person>
    {
        Task<Person> GetPersonWithDetailsAsync(Guid id);
    }
}