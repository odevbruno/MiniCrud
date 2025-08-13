using MiniCrud.src.Core.Entities;

namespace MiniCrud.src.Core.Interfaces
{
  public interface ICustomerRepository
  {
    void Add(Customer customer);
    IEnumerable<Customer> GetAll();
    Customer? GetById(Guid id);
    Customer? Update(Customer customer);
    bool Delete(Guid id);
  }
}
