using MiniCrud.src.Core.Entities;
using MiniCrud.src.Core.Interfaces;

namespace MiniCrud.src.Core.UseCases
{
  public class UpdateCustomer(ICustomerRepository _repository)
  {
    private readonly ICustomerRepository _repository = _repository;

    public Customer? Execute(Customer customer)
    {
      return _repository.Update(customer);
    }
    
  }
}