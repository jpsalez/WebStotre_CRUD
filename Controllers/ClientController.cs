using System.Data.Common;
using System.Reflection.Metadata.Ecma335;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using WebStore.Controllers;
using WebStore.Data;
using WebStore.Extensions;
using WebStore.Models;
using WebStore.ViewModels;


[ApiController]
public class ClientController : ControllerBase
{



    [HttpGet("v1/clients")]
    public async Task<IActionResult> GetAsync([FromServices] DataContext context)
    {
        try
        {

            var clients = await context.Clients.ToListAsync();
            return Ok(new ResultDTO<List<Client>>(clients));
        }
        catch (Exception e)
        {
            return StatusCode(500, new ResultDTO<Client>(ModelState.GetErrors()));
        }
    }

    [HttpGet("v1/clients/{id:int}")]
    public async Task<IActionResult> GetByIdAsync([FromRoute] int id, [FromServices] DataContext context)
    {
        try
        {
            var client = await context.Clients.FirstOrDefaultAsync(x => x.Id == id);
            return Ok(new ResultDTO<Client>(client));
        }
        catch (Exception e)
        {
           return StatusCode(500, new ResultDTO<Client>(ModelState.GetErrors()));
        }

    }




    [HttpPost("v1/clients/")]
    public async Task<IActionResult> PostAsync([FromBody] EditorClientDTO model, [FromServices] DataContext context)
    {
        try
        {
            Client client = new Client
            {
                Id = 0,
                Orders = [],
                Name = model.Name,
                age = model.age
            };

            await context.Clients.AddAsync(client);
            await context.SaveChangesAsync();
             
            return Created($"v1/clients/{client.Id}", new ResultDTO<Client>(client));
        }
        catch (DbUpdateException e)
        {
            return StatusCode(500, new ResultDTO<Client>(ModelState.GetErrors()));
        }
        catch
        {
            return StatusCode(500, new ResultDTO<Client>(ModelState.GetErrors()));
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
            return Ok(new ResultDTO<Client>(client));
        }
         catch (DbUpdateException e)
        {
            return StatusCode(500, new ResultDTO<Client>(ModelState.GetErrors()));
        }
        catch
        {
            return StatusCode(500, new ResultDTO<Client>(ModelState.GetErrors()));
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

             return Ok(new ResultDTO<Client>(client));
        }
          catch (DbUpdateException e)
        {
            return StatusCode(500, new ResultDTO<Client>(ModelState.GetErrors()));
        }
        catch
        {
            return StatusCode(500, new ResultDTO<Client>(ModelState.GetErrors()));
        }
    }


















}