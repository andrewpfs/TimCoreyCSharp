using System.Runtime.ExceptionServices;
using APIMiniProject.Models;
using Microsoft.AspNetCore.Mvc;

namespace APIMiniProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PersonController : ControllerBase
{
    [HttpPost(Name = "Person")]
    public PersonModel Post(string firstName = "", string lastName = "", bool isActive = false)
    {
        PersonModel person = new PersonModel
        {
            FirstName = firstName,
            LastName = lastName,
            IsActive = isActive
        };
        
        return person;
    }
}