using AutoMapper;
using Demo.DAL.Models;
using Demo.PL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Buffers;
using System.Data;
using System.Threading.Tasks;

namespace Demo.PL.Controllers
{
    [Authorize]
    public class UserController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;

        public UserController(UserManager<AppUser> userManager,IMapper mapper)
        {
            _userManager = userManager;
            _mapper = mapper;
        }
        public async Task<IActionResult> Index(string SearchValue="")
        {
            var query = _userManager.Users.AsQueryable();

            if (!string.IsNullOrEmpty(SearchValue))
            {
                query = query.Where(u => /*u.Email != null &&*/
                                         u.Email.Trim().ToLower().Contains(SearchValue.Trim().ToLower()));
            }

            var users = await query.ToListAsync();
            if (users.Count == 0)
            {
                ViewBag.Message = "No users found matching your search.";
                return View(new List<UserViewModel>());
            }


            var mappedUsers = await Task.WhenAll(users.Select(async u => new UserViewModel
            {
                Id = u.Id,
                FName = u.FirstName,
                LName = u.LastName,
                Email = u.Email,
                PhoneNumber = u.PhoneNumber,
                Roles = await _userManager.GetRolesAsync(u)
            }));
            ViewData["SearchValue"] = SearchValue;
            return View(mappedUsers.ToList());
        }//index

        #region Index ByAppUser
        ///public async Task<IActionResult> Index(string searchValue="")
        ///{
        ///    //var users = new List<AppUser>();
        ///    List<AppUser> users;
        ///    if (string.IsNullOrEmpty(searchValue))
        ///        users = await _userManager.Users.ToListAsync();
        ///    else
        ///        users = await _userManager.Users.Where(u => u.Email != null &&
        //u.Email.Trim().ToLower().Contains(SearchValue.Trim().ToLower()));
        ///    return View(users);
        ///}
        #endregion

        //details
        #region Details ByAppUser
        //public async Task<IActionResult> Details(string id, string viewName = "Details")
        //{
        //    if (id == null) return BadRequest();
        //    var user =await _userManager.FindByIdAsync(id);
        //    if (user == null) return NotFound();
        //    return View(viewName, user);

        //}
        #endregion

        [HttpGet]
        public async Task<IActionResult> Details(string id, string viewName = "Details")
        {
            if (id == null) return BadRequest();
            var user =await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            var mappedUser = _mapper.Map<AppUser,UserViewModel>(user);

            return View(viewName,mappedUser);
        }
        //edit
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            return await Details(id, "Edit");
        }
        [HttpPost]
        public async Task<IActionResult> Edit(UserViewModel userVM,[FromRoute]string id)
        {
            if (id!=userVM.Id)
                return BadRequest();
            if (!ModelState.IsValid)
                return View(userVM);

            try
            {
                var user = await _userManager.FindByIdAsync(userVM.Id);
                if (user == null) return NotFound();
                //map ViewModel to Model
                _mapper.Map<UserViewModel, AppUser>(userVM, user);
                var result = await _userManager.UpdateAsync(user);
                if (result.Succeeded)
                    return RedirectToAction("Index");
                else
                {
                    foreach (var error in result.Errors)
                        ModelState.AddModelError("", error.Description);
                    return View(userVM);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(userVM);
            }

        }//edit

        //delete
        [HttpGet]
        public async Task<IActionResult> Delete(string id)
        {
            return await Details(id, "Delete");
        }
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(UserViewModel userVM,[FromRoute]string id)
        {
            if (id != userVM.Id)
                return BadRequest();
            try
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user == null) return NotFound();
                var result = await _userManager.DeleteAsync(user);
                if (result.Succeeded)
                    return RedirectToAction("Index");
                else
                {
                    foreach (var error in result.Errors)
                        ModelState.AddModelError("", error.Description);
                    return View("Delete", _mapper.Map<AppUser, UserViewModel>(user));
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                var user = await _userManager.FindByIdAsync(id);
                return View("Delete", _mapper.Map<AppUser, UserViewModel>(user));
            }
        }//delete



    }//UserController
}
