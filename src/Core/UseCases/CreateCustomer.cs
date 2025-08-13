using MiniCrud.src.Core.Entities;
using MiniCrud.src.Core.Interfaces;

namespace MiniCrud.src.Core.UseCases
{
  public class CreateCustomer(ICustomerRepository _repository)
  {
    private readonly ICustomerRepository _repository = _repository;

    public void Execute(Customer customer)
    {
      _repository.Add(customer);
    }
    
  }
}