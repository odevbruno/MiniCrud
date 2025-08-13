using MiniCrud.src.Core.UseCases;

namespace MiniCrud.src.Core.Entities
{
  public class Customer
  {
    public Guid Id { get; private set;}
    public string Name { get; private set;}
    public string Phone { get; private set;}

    public override string ToString()
    {
      return $"\nId: {Id}\nNome: {Name}\nPhone: {Phone}";
    }

    public Customer(string name, string phone)
    {
      if (string.IsNullOrEmpty(name) || string.IsNullOrWhiteSpace(name))
        throw new ArgumentException("Name is required");

      if (string.IsNullOrEmpty(phone) || string.IsNullOrWhiteSpace(phone))
        throw new ArgumentException("Phone is required");

      Id = Guid.NewGuid();
      this.Name = name;
      this.Phone = phone;
    }

  public void Update(string name, string phone)
  {
    if(!string.IsNullOrWhiteSpace(name))
      this.Name = name;
      
    if(!string.IsNullOrWhiteSpace(phone))
      this.Phone = phone;   
  }
  }
}