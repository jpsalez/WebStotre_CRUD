using System.ComponentModel.DataAnnotations;

namespace WebStore.ViewModels
{

    public class EditorClientDTO
    {

        [Required]
        public string Name { get; set; }
        [Required]
        public int age { get; set; }

            

    }


}