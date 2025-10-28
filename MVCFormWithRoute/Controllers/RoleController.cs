using AutoMapper;
using Demo.DAL.Models;
using Demo.PL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Threading.Tasks;

namespace Demo.PL.Controllers
{
    [Authorize]
    public class RoleController : Controller
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IMapper _mapper;

        public RoleController(RoleManager<IdentityRole> roleManager, IMapper mapper)
        {
            _roleManager = roleManager;
            _mapper = mapper;
        }
        public async Task<IActionResult> Index(string searchValue)
        {
            if (string.IsNullOrEmpty(searchValue))
            {
                var allRoles = await _roleManager.Roles.ToListAsync();
                if (allRoles.Count == 0)
                {
                    ViewBag.Message = "There is No Roles found.";
                    return View(new List<RoleViewModel>());
                }
                var mappedRoleVM = _mapper.Map<IEnumerable<IdentityRole>, IEnumerable<RoleViewModel>>(allRoles);
                return View(mappedRoleVM);
            }
            else
            {
                var roles = await _roleManager.Roles
                                    .Where(r => r.Name.Trim().ToLower().Contains(searchValue.Trim().ToLower()))
                                    .ToListAsync();
                if (roles.Count == 0)
                {
                    ViewBag.Message = "No Roles foundmatch search.";
                    return View(new List<RoleViewModel>());
                }
                var mappedRoleVM = _mapper.Map<IEnumerable<IdentityRole>, IEnumerable<RoleViewModel>>(roles);
                return View(mappedRoleVM);
            }
        }//index
        #region Better Clean Index
        //public async Task<IActionResult> Index(string searchValue)
        //{
        //    var rolesQuery = _roleManager.Roles.AsQueryable();

        //    if (!string.IsNullOrEmpty(searchValue))
        //        rolesQuery = rolesQuery.Where(r => r.Name.Contains(searchValue));

        //    var roles = await rolesQuery.ToListAsync();

        //    if (roles.Count == 0)
        //    {
        //        ViewBag.Message = string.IsNullOrEmpty(searchValue)
        //            ? "There is no roles found."
        //            : "No roles found matching your search.";
        //        return View(new List<RoleViewModel>());
        //    }

        //    var mappedRoles = _mapper.Map<IEnumerable<IdentityRole>, IEnumerable<RoleViewModel>>(roles);
        //    return View(mappedRoles);
        //}

        #endregion
        //create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(RoleViewModel roleVM)
        {
            if (ModelState.IsValid)
            {
                var mappedRole = _mapper.Map<RoleViewModel, IdentityRole>(roleVM);
                var result = await _roleManager.CreateAsync(mappedRole);
                if (result.Succeeded)
                {
                    return RedirectToAction("Index");
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return View(roleVM);
        }

        #region (Details Edit and Delete) from UserController

        [HttpGet]
        public async Task<IActionResult> Details(string id, string viewName = "Details")
        {
            if (id == null) return BadRequest();
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null) return NotFound();
            var mappedRoleVM = _mapper.Map<IdentityRole, RoleViewModel>(role);

            return View(viewName, mappedRoleVM);
        }
        //edit
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            return await Details(id, "Edit");
        }
        [HttpPost]
        public async Task<IActionResult> Edit(RoleViewModel RoleVM, [FromRoute] string id)
        {
            if (id != RoleVM.Id)
                return BadRequest();
            if (!ModelState.IsValid)
                return View(RoleVM);

            try
            {
                var user = await _roleManager.FindByIdAsync(RoleVM.Id);
                if (user == null) return NotFound();
                //map ViewModel to Model
                _mapper.Map<RoleViewModel, IdentityRole>(RoleVM, user);
                var result = await _roleManager.UpdateAsync(user);
                if (result.Succeeded)
                    return RedirectToAction("Index");
                else
                {
                    foreach (var error in result.Errors)
                        ModelState.AddModelError("", error.Description);
                    return View(RoleVM);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(RoleVM);
            }

        }//edit

        //delete
        [HttpGet]
        public async Task<IActionResult> Delete(string id)
        {
            return await Details(id, "Delete");
        }
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(RoleViewModel roleVM, [FromRoute] string id)
        {
            if (id != roleVM.Id)
                return BadRequest();
            try
            {
                var role = await _roleManager.FindByIdAsync(id);
                if (role == null) return NotFound();
                var result = await _roleManager.DeleteAsync(role);
                if (result.Succeeded)
                    return RedirectToAction("Index");
                else
                {
                    foreach (var error in result.Errors)
                        ModelState.AddModelError("", error.Description);
                    return View("Delete", _mapper.Map<IdentityRole, RoleViewModel>(role));
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                var role = await _roleManager.FindByIdAsync(id);
                return View("Delete", _mapper.Map<IdentityRole, RoleViewModel>(role));
            }
        }//delete

        #endregion

    }//RoleController
}
