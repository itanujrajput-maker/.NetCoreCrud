using Feb19Crud.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Feb19Crud.Controllers
{
    public class HomeController : Controller
    {
        private readonly DbAccessLayer accessLayer;
        public HomeController()
        {
            accessLayer=new DbAccessLayer();
        }
        public IActionResult Index()
        {
            List<Employee> emp = accessLayer.GetAllEmp();
            return View(emp);
        }

        public IActionResult Edit(int? Id)
        {
            Employee Emp = accessLayer.GetDetailsById(Id);
            return View(Emp);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Employee emp)
        {
            try
            {
                accessLayer.UpdateEmpDetails(emp);
                return RedirectToAction("Index");
            }
            catch (Exception)
            {

                return View();
            }
        }
        public IActionResult Details(int? Id)
        {
            Employee Emp = accessLayer.GetDetailsById(Id);
            return View(Emp);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Employee emp)
        {
            try
            {
                accessLayer.CreateEmp(emp);
                return RedirectToAction("Index");
            }
            catch (Exception)
            {

                return View();
            }
        
        }

        public IActionResult Delete(int? Id)
        {
            Employee Emp = accessLayer.GetDetailsById(Id);
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Employee emp)
        {
            accessLayer.DeleteEmp(emp);
            return RedirectToAction("Index");
        }
        public IActionResult Privacy()
        {
            return View();
        }

      
    }
}
