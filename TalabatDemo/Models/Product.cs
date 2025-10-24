using System.ComponentModel.DataAnnotations;

namespace ApiDemo.Models;

public class Product
{
    public int Id { get; set; }
    [Required]
    public string Name { get; set; }
}