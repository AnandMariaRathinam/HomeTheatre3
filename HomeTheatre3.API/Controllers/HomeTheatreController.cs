using Microsoft.AspNetCore.Mvc;

using HomeTheatre3.Application.DTOs;
using HomeTheatre3.Application.Interfaces;

namespace HomeTheatre3.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HomeTheatreController : ControllerBase
{
    private readonly IHomeTheatreService _service;

    public HomeTheatreController(
        IHomeTheatreService service)
    {
        _service = service;
    }

    // GET: api/HomeTheatre

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result =
            await _service.GetAllAsync();

        return Ok(result);
    }


    // GET: api/HomeTheatre/1

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result =
            await _service.GetByIdAsync(id);

        if (result == null)
        {
            return NotFound(new
            {
                Message = "Record not found"
            });
        }

        return Ok(result);
    }


    // POST: api/HomeTheatre

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateHomeTheatreDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var id =
            await _service.CreateAsync(request);

        return Ok(new
        {
            Message = "Created Successfully",

            Id = id
        });
    }


    // PUT: api/HomeTheatre/1

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,

        [FromBody]
        CreateHomeTheatreDto request)
    {
        var result =
            await _service.UpdateAsync(
                id,
                request);

        if (!result)
        {
            return NotFound(new
            {
                Message = "Record not found"
            });
        }

        return Ok(new
        {
            Message = "Updated Successfully"
        });
    }


    // DELETE: api/HomeTheatre/1

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id)
    {
        var result =
            await _service.DeleteAsync(id);

        if (!result)
        {
            return NotFound(new
            {
                Message = "Record not found"
            });
        }

        return Ok(new
        {
            Message = "Deleted Successfully"
        });
    }
}