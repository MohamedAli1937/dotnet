using TP1.Models;
namespace TP1.ViewModels;

public class MovieCustomerViewModel
{
    public Movie Movie { get; set; } = new();
    public List<Customer> Customers { get; set; } = new();
}
