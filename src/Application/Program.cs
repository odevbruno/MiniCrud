using Microsoft.Extensions.DependencyInjection;
using MiniCrud.src.Core.Entities;
using MiniCrud.src.Core.Interfaces;
using MiniCrud.src.Core.UseCases;
using MiniCrud.src.Infrastructure;

public class Program
{
  public static void Main()
  {
    //*  Criar container de DI
    ServiceCollection services = new();

    //* Registrar dependências
    services.AddScoped<ICustomerRepository, FileCustomerRepository>();
    services.AddScoped<CreateCustomer>();
    services.AddScoped<FindAllCustomer>();
    services.AddScoped<FindOneCustomer>();
    services.AddScoped<DeleteCustomer>();
    services.AddScoped<UpdateCustomer>();

    //* Construir o provider
    ServiceProvider provider = services.BuildServiceProvider();

    //* Resgatar e usar casos de uso
    var handleCreateCustomer = provider.GetRequiredService<CreateCustomer>();
    var handleFindOneCustomer = provider.GetRequiredService<FindOneCustomer>();
    var handleFindAllCustomer = provider.GetRequiredService<FindAllCustomer>();
    var handleDeleteCustomer = provider.GetRequiredService<DeleteCustomer>();
    var handleUpdateCustomer = provider.GetRequiredService<UpdateCustomer>();

    Customer customer = new("Bruno Olv", "(92) 9 8203-6244");

    handleCreateCustomer.Execute(customer);
    Console.WriteLine($"Novo cliente: {customer.Id}");

    Customer? client_detail = handleFindOneCustomer.Execute(customer.Id);
    Console.WriteLine($"Dados do novo cliente: {client_detail?.ToString()}");

    IEnumerable<Customer> customers = handleFindAllCustomer.Execute();
    customers.LogAsJs("Clientes Cadastrados:");

    customer.Update("oDevBruno", customer.Phone);
    Customer? updatedCustomer = handleUpdateCustomer.Execute(customer);
    Console.WriteLine($"Novo cliente atualizado: {updatedCustomer?.ToString()}");
    
    bool deletedCustomer = handleDeleteCustomer.Execute(customer.Id);
    Console.WriteLine($"Cliente deletado: {(deletedCustomer ? "Sim" : "Não")}");
  }
}