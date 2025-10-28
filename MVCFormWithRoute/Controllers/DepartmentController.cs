using Demo.BLL.Interfaces;
using Demo.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Demo.PL.Controllers
{
    [Authorize]
    public class DepartmentController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        //private readonly IDepartmentRepository _departmentRepository;

        public DepartmentController(IUnitOfWork unitOfWork /*IDepartmentRepository departmentRepository*/)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IActionResult> Index()
        {
            var departments = await _unitOfWork.DepartmentRepository.GetAllAsync();
            return View(departments);
        }
        public async Task<IActionResult> Details(int? id,string viewName= "Details") {
            if (id is null) return BadRequest();
            var department = await _unitOfWork.DepartmentRepository.GetByIdAsync(id.Value);
            if (department == null)
            {
                return NotFound();
            }
            return View(viewName, department);
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Department department)
        {
            if (ModelState.IsValid)
            {
                await _unitOfWork.DepartmentRepository.AddAsync(department);
                int result= await _unitOfWork.CompleteAsync();
                if (result > 0)
                    TempData["SuccessMessage"] = "Department created successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(department);
        }
        //Edit
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            //if (id is null) return BadRequest();
            //var department = _departmentRepository.GetById(id.Value);
            //if (department == null)
            //{
            //    return NotFound();
            //}
            return await Details(id, "Edit");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Department department, [FromRoute] int id)
        {
            if (department.Id != id) return BadRequest();
            if (ModelState.IsValid)
            {
                try
                {
                    _unitOfWork.DepartmentRepository.Update(department);
                    await _unitOfWork.CompleteAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    //1- log exception
                    //2- show in form
                    ModelState.AddModelError(string.Empty, ex.Message);
                }

            }
            return View(department);
        }
        ////delete 1st way but you need to pass the department object in the delete view(Form)
        //[HttpGet]
        //public IActionResult Delete(int? id)
        //{
        //    //return View(department);
        //    return Details(id, "Delete");
        //}
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public IActionResult Delete(Department department, [FromRoute] int id)
        //{
        //    if (department.Id != id) return BadRequest();
        //    try
        //    {
        //        _departmentRepository.Delete(department);
        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch (Exception ex)
        //    {
        //        //1- log exception
        //        //2- show in form
        //        ModelState.AddModelError(string.Empty, ex.Message);
        //        return View(department);
        //    }
        //}



        //delete 2nd way
        // GET: Department/Delete/5
        // GET: Shows delete confirmation page
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            return await Details(id, "Delete");
        }

        // POST: Department/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var department = await _unitOfWork.DepartmentRepository.GetByIdAsync(id);
            if (department == null)
            {
                return NotFound();
            }
            try
            {
                _unitOfWork.DepartmentRepository.Delete(department);
                await _unitOfWork.CompleteAsync();
                return RedirectToAction(nameof(Index));

            }
            catch (Exception ex)
            {
                //1- log exception
                //2- show in form
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(department);
            }

        }




    }//DepartmentController
}
