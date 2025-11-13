using Microsoft.AspNetCore.Mvc;
using MyWeb.Models;
using System.Net.Http;
using System.Net.Http.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyWeb.Controllers
{
    public class UserController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string apiBaseUrl = "api/user";

        public UserController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        private HttpClient Client() => _httpClientFactory.CreateClient("ApiClient");

        // ✅ Get all students
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var students = await Client().GetFromJsonAsync<List<Student>>(apiBaseUrl) ?? new List<Student>();
                return View(students);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Cannot load students: {ex.Message}";
                return View(new List<Student>());
            }
        }

        // ✅ Add student
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddStudent(Student student)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Invalid student data!";
                return RedirectToAction("Index");
            }

            try
            {
                var response = await Client().PostAsJsonAsync(apiBaseUrl, student);
                if (!response.IsSuccessStatusCode)
                {
                    var apiError = await response.Content.ReadAsStringAsync();
                    TempData["Error"] = $"Error adding student: {apiError}";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Exception adding student: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        // ✅ Edit student
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditStudent(Student student)
        {
            try
            {
                var response = await Client().PutAsJsonAsync($"{apiBaseUrl}/{student.Id}", student);
                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Error updating student.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Exception updating student: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        // ✅ Delete student (POST form calls API DELETE)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteStudent(Guid id)
        {
            try
            {
                var response = await Client().DeleteAsync($"{apiBaseUrl}/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    var apiError = await response.Content.ReadAsStringAsync();
                    TempData["Error"] = $"Error deleting student: {apiError}";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Exception deleting student: {ex.Message}";
            }

            return RedirectToAction("Index");
        }
    }
}
