using MiniCrud.src.Core.Entities;
using MiniCrud.src.Core.Interfaces;
using System.Text.Json;

namespace MiniCrud.src.Infrastructure
{
  public class FileCustomerRepository : ICustomerRepository
  {
    private readonly string _filePath = "customers.json";
    private readonly List<Customer> _customers = [];

    public FileCustomerRepository()
    {
      if (File.Exists(this._filePath))
      {
        var json = File.ReadAllText(this._filePath);
        this._customers = JsonSerializer.Deserialize<List<Customer>>(json) ?? new List<Customer>();
      }
    }

    private void Save()
    {
      var json = JsonSerializer.Serialize(this._customers);
      File.WriteAllText(this._filePath, json);
    }

    public void Add(Customer customer)
    {
      this._customers.Add(customer);
      this.Save();
    }

    public IEnumerable<Customer> GetAll()
    {
      return this._customers;
    }
    
    public Customer? GetById(Guid id)
    {
      return _customers.Find(c => c.Id == id);
    }

    public Customer? Update(Customer customer)
    {
      int index = this._customers.FindIndex(c => c.Id == customer.Id);
      if (index < 0)
      {
        throw new ArgumentException("index is negative");
      }
      this._customers[index] = customer;
      this.Save();
      return this._customers.Find(c => c.Id == customer.Id);
    }

    public bool Delete(Guid id)
    {
      var deleted = this._customers.RemoveAll(c => c.Id == id);
      this.Save();
      return deleted > 0;
    }
  }
}