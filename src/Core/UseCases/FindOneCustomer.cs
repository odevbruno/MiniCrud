using MiniCrud.src.Core.Entities;
using MiniCrud.src.Core.Interfaces;

namespace MiniCrud.src.Core.UseCases
{
  public class FindOneCustomer(ICustomerRepository _repository)
  {
    private readonly ICustomerRepository _repository = _repository;
    public Customer Execute(Guid id)
    {
      // Validações (regras de negócio)
      ArgumentNullException.ThrowIfNull(id, nameof(id));
      if (id == Guid.Empty)
        throw new ArgumentException("ID inválido", nameof(id));

      // Busca no repositório
      var customer = _repository.GetById(id) ?? throw new ArgumentNullException(id.ToString());
      return customer;
    }


  }
}