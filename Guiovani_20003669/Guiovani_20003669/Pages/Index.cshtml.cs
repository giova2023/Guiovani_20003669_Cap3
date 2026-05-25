using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Guiovani_20003669.Pages
{
    public class IndexModel : PageModel
    {
        public string NombreVisitante { get; set; } = string.Empty;

        public void OnGet()
        {
            NombreVisitante = "Guiovani";
        }
    }
}