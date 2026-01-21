using CRUD_API_APP.Models;
using Microsoft.AspNetCore.Mvc;

namespace CRUD_API_APP.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly HttpClient _http;

        public DepartmentController(IHttpClientFactory httpFactory)
        {
            _http = httpFactory.CreateClient();
        }

        public IActionResult Dept_Index()
        {
            return View();
        }

        // GET: Show Department Add Form
        public IActionResult Dept_Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Dept_Add(Department dept)
        {
            var response = await _http.PostAsJsonAsync("https://localhost:7142/api/DepartmentApi", dept);

            if (response.IsSuccessStatusCode)
            {
                TempData["Message"] = "Department added successfully!";
                return RedirectToAction("Dept_Add");
            }

            ViewBag.Message = "Failed to add department.";
            return View(dept);
        }


        public async Task<IActionResult> Dept_Update(int id)
        {
            var dept = await _http.GetFromJsonAsync<Department>($"https://localhost:7142/api/DepartmentApi/{id}");

            return View(dept);
        }

        [HttpPost]
        public async Task<IActionResult> Dept_Update(Department dept)
        {
            await _http.PutAsJsonAsync($"https://localhost:7142/api/DepartmentApi/{dept.Id}", dept);

            TempData["Message"] = "Department Updated Successfully!";

            return RedirectToAction("Dept_Display");
        }

        public async Task<IActionResult> Dept_Delete(int id)
        {
            await _http.DeleteAsync($"https://localhost:7142/api/DepartmentApi/{id}");

            TempData["Message"] = "Department Deleted Successfully!";

            return RedirectToAction("Dept_Display");
        }

        public async Task<IActionResult> Dept_Display()
        {
            var departments = await _http.GetFromJsonAsync<List<Department>>("https://localhost:7142/api/DepartmentApi");

            return View(departments);
        }


        public async Task<IActionResult> Dept_GetById(int id)
        {
                var response = await _http.GetAsync($"https://localhost:7142/api/DepartmentApi/{id}");

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    TempData["Message"] = $"Department with ID {id} Not Available!";
                    return RedirectToAction("Dept_GetById");
                }

                if (!response.IsSuccessStatusCode)
                {
                    TempData["Message"] = "Error connecting to API!";
                    return RedirectToAction("Dept_Display");
                }

                var dept = await response.Content.ReadFromJsonAsync<Department>();

            return View(dept);
        }
    }
}
