using MiniCrud.src.Core.Entities;
using MiniCrud.src.Core.Interfaces;

namespace MiniCrud.src.Core.UseCases
{
  public class DeleteCustomer(ICustomerRepository _repository)
  {
    private readonly ICustomerRepository _repository = _repository;
    public bool Execute(Guid id)
    {
      // Validações (regras de negócio)
      ArgumentNullException.ThrowIfNull(id, nameof(id));
      if (id == Guid.Empty)
        throw new ArgumentException("ID inválido", nameof(id));

      // Busca no repositório
      return _repository.Delete(id);
;
    }


  }
}