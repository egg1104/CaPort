using CaPort.DB;
using CaPort.DB_Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;


namespace CaPort.Pages
{
    public class ProjectAModel : PageModel
    {
        //Adding DB Context
        private readonly DbCon _Context;

        // Adding CRUD operations
        private readonly CRUD _Crud;

        //DI DbCon into constructor
        public ProjectAModel(DbCon context, CRUD crud)
        {
            _Context = context;
            _Crud = crud;
        }

        //Binding WebSite to the form
        [BindProperty]
        public WebSite PJ { get; set; } = new WebSite();

        [BindProperty]
        public IFormFile UploadedImage { get; set; }
        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAdd()
        {
            if (!ModelState.IsValid)
            {
                // Model is invalid, redisplay the form with validation errors
                return Page();
            }
            // Save uploaded image to Supplement.Image as byte[]
            if (UploadedImage != null && UploadedImage.Length > 0)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await UploadedImage.CopyToAsync(memoryStream);
                    PJ.Image = memoryStream.ToArray();
                }
            }
            _Crud.CreateEntity(PJ);
            return Page();
        }

        public IActionResult OnPostUpdate()
        {
            var result = _Crud.UpdateEntity(PJ.Id, PJ);
            return Page();
        }

        public IActionResult OnPostDelete()
        {
            var result = _Crud.DeleteEntity(PJ.Id, PJ);
            return Page();
        }
    }
}
