using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Guiovani_20003669.Pages
{
    public class ClientesModel : PageModel
    {
        public string NombreVisitante { get; set; } = string.Empty;
        public string[] Clientes { get; set; } = Array.Empty<string>();

        public void OnGet()
        {
            NombreVisitante = "Guiovani";
            Clientes = new string[]
            {
                "Ana García",
                "Carlos López",
                "María Fernández",
                "Juan Martínez",
                "Laura Sánchez"
            };
        }
    }
}