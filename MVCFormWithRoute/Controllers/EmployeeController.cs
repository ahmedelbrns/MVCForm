using AutoMapper;
using Demo.BLL.Interfaces;
using Demo.BLL.Repositories;
using Demo.DAL.Models;
using Demo.PL.Helpers;
using Demo.PL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace Demo.PL.Controllers
{
    [Authorize]
    public class EmployeeController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public EmployeeController(IUnitOfWork unitOfWork,IMapper mapper)
        {
            //_employeeRepository = employeeRepository;
            //_departmentRepository = departmentRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        // mapping done here
        public async Task<IActionResult> Index(string searchName)
        {
            IEnumerable<Employee> employees;

            if (!string.IsNullOrEmpty(searchName))
            {
                employees = _unitOfWork.EmployeeRepository.SearchByName(searchName);
            }
            else
            {
                employees = await _unitOfWork.EmployeeRepository.GetAllAsync();
            }
            ViewBag.SearchName = searchName;
            // mapping done here
            var mappedEmployees = _mapper.Map<IEnumerable<Employee>, IEnumerable<EmployeeViewModel>>(employees);
            return View(mappedEmployees);
        }

        // mapping done here
        public async Task<IActionResult> Details(int? id, string viewName = "Details")
        {
            if (id == null) return BadRequest();
            var employee = await _unitOfWork.EmployeeRepository.GetByIdAsync(id.Value);
            if (employee == null)
            {
                return NotFound();
            }
            if (viewName == "Delete")
            {
                // mapping Delete done here
                var deleteVM = _mapper.Map<Employee, EmployeeDeleteViewModel>(employee);
                return View("Delete", deleteVM);
            }
            // mapping done here
            var mappedEmployee = _mapper.Map<Employee,EmployeeViewModel>(employee);
            return View(viewName, mappedEmployee);
            ///var mappedEmployee = new Employee
            ///{
            ///    Id = employee.Id,
            ///    Name = employee.Name,
            ///    Age = employee.Age,
            ///    Address = employee.Address,
            ///    Salary = employee.Salary,
            ///    IsActive = employee.IsActive,
            ///    Email = employee.Email,
            ///    PhoneNumber = employee.PhoneNumber,
            ///    HireDate = employee.HireDate,
            ///    DepartmentId = employee.DepartmentId,
            ///    Department = employee.Department
            ///};
        }
        [HttpGet]
        public IActionResult Create()
        {
            ///selectList1
            ///var departments = _departmentRepository.GetAll()
            ///    .Select(d => new SelectListItem
            ///    {
            ///        Value = d.Id.ToString(),
            ///        Text = d.Name
            ///    });
            ///ViewBag.Departments = departments;

            ///selectList2
            //ViewBag.DepartmentsList= _unitOfWork.DepartmentRepository.GetAll();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(EmployeeViewModel employeeVM)
        {
            if (ModelState.ContainsKey("Department"))
            {
                ModelState["Department"].ValidationState = ModelValidationState.Valid;
            }
            if (employeeVM.Image == null)
            {
                ModelState.AddModelError("Image", "Employee image is required");
            }
            if (ModelState.IsValid)
            {
                // Upload image
                if (employeeVM.Image != null)
                {
                    string imageName = DocumentSettings.UploadFile(employeeVM.Image, "Images");
                    employeeVM.ImageName = imageName;
                }

                // mapping done here
                var mappedEmployee = _mapper.Map<EmployeeViewModel, Employee>(employeeVM);
                try
                {
                    // mapping done here
                    await _unitOfWork.EmployeeRepository.AddAsync(mappedEmployee);
                    int result= await _unitOfWork.CompleteAsync();
                    if (result > 0)
                        TempData["SuccessMessage"] = "Employee created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                    return View(employeeVM);
                }

            }
            //ViewBag.DepartmentsList = await _unitOfWork.DepartmentRepository.GetAllAsync();
            return View(employeeVM);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            return await Details(id, "Edit");
        }
        //[HttpPost]
        //public IActionResult Edit(EmployeeViewModel employeeVM, [FromRoute] int id)
        //{
        //    if (id != employeeVM.Id)
        //    {
        //        return BadRequest();
        //    }
        //    if (ModelState.ContainsKey("Department"))
        //    {
        //        ModelState["Department"].ValidationState = ModelValidationState.Valid;
        //    }
        //    if (ModelState.IsValid)
        //    {
        //        // Upload image
        //        if (employeeVM.Image != null)
        //        {
        //            string imageName = DocumentSettings.UploadFile(employeeVM.Image, "Images");
        //            employeeVM.ImageName = imageName;
        //        }



        //        // mapping done here
        //        var mappedEmployee = _mapper.Map<EmployeeViewModel, Employee>(employeeVM);
        //        try
        //        {
        //            _unitOfWork.EmployeeRepository.Update(mappedEmployee);
        //            _unitOfWork.Complete();
        //            return RedirectToAction(nameof(Index));
        //        }
        //        catch (Exception ex)
        //        {
        //            ModelState.AddModelError(string.Empty, ex.Message);
        //            return View(employeeVM);
        //        }

        //    }
        //    return View(employeeVM);

        //}


        //edit2
        //[HttpPost]
        //public IActionResult Edit(EmployeeViewModel employeeVM, [FromRoute] int id)
        //{
        //    if (id != employeeVM.Id)
        //    {
        //        return BadRequest();
        //    }

        //    if (ModelState.ContainsKey("Department"))
        //    {
        //        ModelState["Department"].ValidationState = ModelValidationState.Valid;
        //    }

        //    if (ModelState.IsValid)
        //    {
        //        // تحميل الكيان القديم من قاعدة البيانات
        //        var existingEmployee = _unitOfWork.EmployeeRepository.GetById(employeeVM.Id);
        //        if (existingEmployee == null)
        //            return NotFound();
                //******************************************************************
        //        // تحديث البيانات يدويًا
        //        existingEmployee.Name = employeeVM.Name;
        //        existingEmployee.Age = employeeVM.Age;
        //        existingEmployee.Address = employeeVM.Address;
        //        existingEmployee.Salary = employeeVM.Salary;
        //        existingEmployee.IsActive = employeeVM.IsActive;
        //        existingEmployee.Email = employeeVM.Email;
        //        existingEmployee.PhoneNumber = employeeVM.PhoneNumber;
        //        existingEmployee.HireDate = employeeVM.HireDate;
        //        existingEmployee.DepartmentId = employeeVM.DepartmentId;

        //        // تحديث الصورة لو تم رفع واحدة جديدة
        //        if (employeeVM.Image != null)
        //        {
        //            // حذف الصورة القديمة من السيرفر
        //            if (!string.IsNullOrEmpty(existingEmployee.ImageName))
        //            {
        //                DocumentSettings.DeleteFile(existingEmployee.ImageName, "Images");
        //            }

        //            // رفع الصورة الجديدة وتحديث الاسم
        //            string imageName = DocumentSettings.UploadFile(employeeVM.Image, "Images");
        //            existingEmployee.ImageName = imageName;
        //        }

        //        try
        //        {
        //            _unitOfWork.EmployeeRepository.Update(existingEmployee);
        //            _unitOfWork.Complete();
        //            TempData["SuccessMessage"] = "Employee updated successfully!";
        //            return RedirectToAction(nameof(Index));
        //        }
        //        catch (Exception ex)
        //        {
        //            ModelState.AddModelError(string.Empty, ex.Message);
        //            return View(employeeVM);
        //        }
        //    }

        //    return View(employeeVM);
        //}



        //edit3 
        [HttpPost]
        public async Task<IActionResult> Edit(EmployeeViewModel employeeVM, [FromRoute] int id)
        {
            if (id != employeeVM.Id)
            {
                return BadRequest();
            }

            if (ModelState.ContainsKey("Department"))
            {
                ModelState["Department"].ValidationState = ModelValidationState.Valid;
            }

            if (ModelState.IsValid)
            {
                var existingEmployee = await _unitOfWork.EmployeeRepository.GetByIdAsync(employeeVM.Id);
                if (existingEmployee == null)
                    return NotFound();

                if (employeeVM.Image != null)
                {
                    if (!string.IsNullOrEmpty(existingEmployee.ImageName))
                    {
                        DocumentSettings.DeleteFile(existingEmployee.ImageName, "Images");
                    }

                    string imageName = DocumentSettings.UploadFile(employeeVM.Image, "Images");
                    employeeVM.ImageName = imageName;
                }
                else
                {
                    employeeVM.ImageName = existingEmployee.ImageName;
                }
                //*****************************************************************************************
                // ✅ هنا التعديل
                _mapper.Map(employeeVM, existingEmployee);

                try
                {
                    _unitOfWork.EmployeeRepository.Update(existingEmployee);
                    await _unitOfWork.CompleteAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                    return View(employeeVM);
                }
            }

            return View(employeeVM);
        }





        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            // mapping done here
            return await Details(id, "Delete");
        }
        // mapping done here
        [HttpPost]
        public async Task<IActionResult> Delete(EmployeeDeleteViewModel employeeVM, [FromRoute] int id)
        {
            if (id != employeeVM.Id)
            {
                return BadRequest();
            }
            try
            {
                var mappedEmployee = _mapper.Map<EmployeeDeleteViewModel, Employee>(employeeVM);
                _unitOfWork.EmployeeRepository.Delete(mappedEmployee);
                var result= await _unitOfWork.CompleteAsync();
                if (result > 0 && employeeVM.ImageName is not null)
                    DocumentSettings.DeleteFile(employeeVM.ImageName, "Images");
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(employeeVM);
            }


        }
    }//EmployeeController
}
