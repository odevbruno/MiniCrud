using MiniCrud.src.Core.Entities;
using MiniCrud.src.Core.Interfaces;

namespace MiniCrud.src.Core.UseCases
{
  public class FindAllCustomer(ICustomerRepository _repository)
  {
    private readonly ICustomerRepository _repository = _repository;

    public IEnumerable<Customer> Execute()
    {
      IEnumerable<Customer> customers = _repository.GetAll();
      return customers;
    }
    
  }
}