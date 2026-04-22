using System.Data.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebStore.Controllers;
using WebStore.Data;
using WebStore.Models;


[ApiController]
public class ClientController : ControllerBase
{



    [HttpGet("v1/clients")]
    public async Task<IActionResult> GetAsync([FromServices] DataContext context)
    {
        try
        {
            var clients = await context.Clients.ToListAsync();
            return Ok(clients);
        }
        catch (Exception e)
        {
            return StatusCode(500, "falha interna no servidor");
        }
    }

    [HttpGet("v1/clients/{id:int}")]
    public async Task<IActionResult> GetByIdAsync([FromRoute] int id, [FromServices] DataContext context)
    {
        try
        {
            var clients = await context.Clients.FirstOrDefaultAsync(x => x.Id == id);
            return Ok(clients);
        }
        catch (Exception e)
        {
            return StatusCode(500, "falha interna no servidor");
        }

    }




    [HttpPost("v1/clients/")]
    public async Task<IActionResult> PostAsync([FromBody] Client model, [FromServices] DataContext context)
    {
        try
        {
            await context.Clients.AddAsync(model);
            await context.SaveChangesAsync();
            return Created($"v1/clients/{model.Id}", model);
        }
        catch (DbUpdateException e)
        {
            return StatusCode(500, "05EX09 - não foi possível realizar o cadastro");
        }
        catch (Exception e)
        {
            return StatusCode(500, "05EX10 - Falha interna no servidor");
        }
    }


    [HttpPut("v1/clients/{id:int}")]
    public async Task<IActionResult> PutAync([FromRoute] int id, [FromBody] Client newModel, [FromServices] DataContext context)
    {
        try
        {
            var client = await context.Clients.FirstOrDefaultAsync(x => x.Id == id);

            if (client == null)
                return NotFound();

            client.Name = newModel.Name;
            client.age = newModel.age;

            context.Clients.Update(client);
            await context.SaveChangesAsync();
            return Ok(client);
        }
        catch (DbUpdateException e)
        {
            return StatusCode(500, "05EX09 - não foi possível atualizar o usuário");
        }
        catch (Exception e)
        {
            return StatusCode(500, "05EX10 - Falha interna no servidor");
        }
    }



    [HttpDelete("v1/clients/{id:int}")]
    public async Task<IActionResult> RemoveAync([FromRoute] int id, [FromServices] DataContext context)
    {
        try
        {
            var client = await context.Clients.FirstOrDefaultAsync(x => x.Id == id);
            if (client == null)
                return NotFound();

            context.Clients.Remove(client);
            await context.SaveChangesAsync();

            return Ok(client);
        }
        catch (DbUpdateException e)
        {
            return StatusCode(500, "05EX15 - não foi possível excluir o usuário");
        }
        catch (Exception e)
        {
            return StatusCode(500, "05EX16 - Falha interna no servidor");
        }
    }


















}