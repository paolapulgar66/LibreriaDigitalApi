using Microsoft.AspNetCore.Mvc;
using LibreriaDigitalApi.Models;
using LibreriaDigitalApi.Repositories;

namespace LibreriaDigitalApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookRepository _repository;

    public BooksController(IBookRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Book>>> GetBooks()
    {
        return Ok(await _repository.GetAllAsync());
    }

    [HttpPost]
    public async Task<ActionResult<Book>> CreateBook(Book book)
    {
        await _repository.AddAsync(book);
        // Aquí personalizamos la respuesta con tu nombre y el mensaje de éxito
        return CreatedAtAction(nameof(GetBooks), new { id = book.Id }, new { 
            mensaje = "El libro fue añadido con éxito", 
            usuario = "Paola Acosta",
            libro = book 
        });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        await _repository.DeleteAsync(id);
        // Aquí personalizamos el mensaje de eliminación
        return Ok(new { 
            mensaje = "El libro fue eliminado correctamente",
            usuario = "Paola Acosta"
        });
    }
}  
