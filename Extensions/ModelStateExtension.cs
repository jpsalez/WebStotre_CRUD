using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace WebStore.Extensions;

 public static class ModelStateExtension
{
    
    public static List<String> GetErrors(this ModelStateDictionary modelState)
    {

        return modelState.Values.SelectMany(m => m.Errors).Select(m => m.ErrorMessage).ToList();
    }


}
