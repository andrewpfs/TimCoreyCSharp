using System.ComponentModel.DataAnnotations;

namespace BlazorMiniProject.Models;

public class AddressModel
{
    [Required] public string StreetNumber { get; set; }
    [Required] public string StreetName { get; set; }
    [Required] public string City { get; set; }
    [Required] public string State { get; set; }
}