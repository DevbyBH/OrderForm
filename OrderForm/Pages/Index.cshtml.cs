using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OrderForm.Models;

namespace OrderForm.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public Order Order { get; set; } = new();

        private readonly ILogger<IndexModel> _logger;

        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {

        }
        public IActionResult OnPost()
        {
            if(Order.Product == "Mug")
            {
                ModelState.AddModelError("Order.Product", "Sorry, we are out of Mugs!");
            }
            if(!ModelState.IsValid)
            {
                return Page();
            }
            else
            {
                return Redirect("OrderConfirmation");
            }
        }
    }
}
