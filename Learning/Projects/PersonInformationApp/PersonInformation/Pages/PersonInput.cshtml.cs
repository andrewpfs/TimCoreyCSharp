using System.Runtime.ExceptionServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PersonInformation.Pages;

public class PersonInput : PageModel
{
    [BindProperty] public Person Input { get; set; } = new Person();

    public void OnGet()
    {

    }

    public IActionResult OnPost()
    {
        if (ModelState.IsValid == false)
        {
            return Page();
        }

        return RedirectToPage("./Index");
    }
}
public class Person
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";  
    public string Email { get; set; } = "";
}