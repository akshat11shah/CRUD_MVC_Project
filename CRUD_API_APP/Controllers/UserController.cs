using CRUD_API_APP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net.Http.Json;

namespace CRUD_API_APP.Controllers
{
    public class UserController : Controller
    {
        private readonly HttpClient _http;

        public UserController(IHttpClientFactory httpFactory)
        {
            _http = httpFactory.CreateClient();
        }

        // --------------------------------------------------------------------------------INDEX 
        public IActionResult User_Index()
        {
            return View();
        }

        // -------------------------------------------------------------------- Load Dept List in DropDown and Add User Page.
        [HttpGet] 
        public async Task<IActionResult> User_Add()
        {
            var departments = await _http.GetFromJsonAsync<List<Department>>("https://localhost:7142/api/DepartmentApi");
            ViewBag.DeptList = new SelectList(departments, "Id", "DeptName");
            return View();
        }

        // --------------------------------------------------------------------- will add user to DB
        [HttpPost] 
        public async Task<IActionResult> User_Add(User user)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Message = "Please fill all required fields.";

                var departments = await _http.GetFromJsonAsync<List<Department>>("https://localhost:7142/api/DepartmentApi");
                ViewBag.DeptList = new SelectList(departments, "Id", "DeptName", user?.DeptID);

                return View(user);
            }

            var response = await _http.PostAsJsonAsync("https://localhost:7142/api/UserApi", user);

            if (response.IsSuccessStatusCode)
            {
                TempData["Message"] = "User Added Successfully!";
                return RedirectToAction("User_Add");
            }

            var depts = await _http.GetFromJsonAsync<List<Department>>("https://localhost:7142/api/DepartmentApi");
            ViewBag.DeptList = new SelectList(depts, "Id", "DeptName", user?.DeptID);

            return View(user);
        }

        // --------------------------------------------------------------------------- Display All Users
        [HttpGet]
        public async Task<IActionResult> User_Display()
        {
            var departments = await _http.GetFromJsonAsync<List<Department>>("https://localhost:7142/api/DepartmentApi");

            var users = await _http.GetFromJsonAsync<List<User>>("https://localhost:7142/api/UserApi");

            if (users == null || users.Count == 0)
            {
                TempData["Message"] = "There is no User Record";
                return View(new List<User>());
            }

            foreach (var user in users)
            {
                user.Department = departments?.FirstOrDefault(d => d.Id == user.DeptID);
            }

            return View(users);
        }

        // --------------------------------------------------------------------------- Update users (Load user data in form)
        public async Task<IActionResult> User_Update(int id)
        {
            var user = await _http.GetFromJsonAsync<User>(
                $"https://localhost:7142/api/UserApi/{id}");

            if (user == null)
                return NotFound();

            var departments = await _http.GetFromJsonAsync<List<Department>>(
                "https://localhost:7142/api/DepartmentApi");

            ViewBag.DeptList = new SelectList(departments, "Id", "DeptName", user.DeptID);
            return View(user);
        }

        // ---------------------------------------------------------------------------- Update User (Submit updated data)
        [HttpPost]
        public async Task<IActionResult> User_Update(User user)
        {
            var response = await _http.PutAsJsonAsync(
                $"https://localhost:7142/api/UserApi/{user.id}", user);

            if (response.IsSuccessStatusCode)
            {
                TempData["Message"] = "User Updated Successfully!";
                return RedirectToAction("User_Display");
            }

            TempData["Message"] = "Error updating user!";

            var departments = await _http.GetFromJsonAsync<List<Department>>(
                "https://localhost:7142/api/DepartmentApi");

            ViewBag.DeptList = new SelectList(departments, "Id", "DeptName", user.DeptID);
            return View(user);
        }

        // --------------------------------------------------------------------------- Delete User
        [HttpPost]
        public async Task<IActionResult> User_Delete(int id)
        {
            await _http.DeleteAsync(
                $"https://localhost:7142/api/UserApi/{id}");

            TempData["Message"] = "User Deleted Successfully!";
            return RedirectToAction("User_Display");
        }

        // ---------------------------------------------------------------------------- Get Users by Department Name
        [HttpGet]
        public async Task<IActionResult> User_GetById(int? deptId)
        {
            var departments = await _http.GetFromJsonAsync<List<Department>>("https://localhost:7142/api/DepartmentApi");
            ViewBag.DeptList = new SelectList(departments, "Id", "DeptName", deptId);

            var users = new List<User>();

            if (deptId.HasValue)
            {
                var allUsers = await _http.GetFromJsonAsync<List<User>>("https://localhost:7142/api/UserApi");
                users = allUsers?.Where(u => u.DeptID == deptId.Value).ToList();

                if (users.Count == 0)
                    TempData["Message"] = "No users found for this department!";

                users.ForEach(u => u.Department = departments?.FirstOrDefault(d => d.Id == u.DeptID));
            }
            else
            {
                TempData["Message"] = "Please select another department.";
            }

                return View(users);
        }
    }
}
