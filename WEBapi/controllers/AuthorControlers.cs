using Domain.Models;
using Infrastructure.Repositories.AuthorRepository;
using Microsoft.AspNetCore.Mvc;
namespace WEBapi.controllers;
[ApiController]
[Route("api/[controller]")]
public class AuthorControlers : ControllerBase
{
    
private readonly AuthorRepository Au = new AuthorRepository();
[HttpGet]
public async Task<List<Author>> GetAll()
{
    return await Au.GetAllAsync();
}

[HttpPost]
public async Task<IActionResult> AddAuthor(Author author)
{
    await Au.AddAsync(author);
    return Ok();
}
[HttpPut]
public async Task<IActionResult> UpdateAuthor(Author author)
{
    await Au.UpdateAsync(author);
    return Ok();
}
[HttpDelete("{id}")]
public async Task<IActionResult> DeleteAuthor(int id)
{
    await Au.DeleteAsync(id);
    return Ok();
}
}