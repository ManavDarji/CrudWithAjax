using CrudWithAjax2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace CrudWithAjax2.Controllers
{
    [ApiController]
    [Route("[Controller]")]
    public class UserController : Controller
    {
        [HttpGet("Index")]
        public IActionResult Index()
        {
            return View();
        }
        private readonly AddDbContex _addDbContex;
        public UserController(AddDbContex contex)
        {
            _addDbContex = contex;
        }
        [HttpPost]
        public async Task<IActionResult> Create(UserViewModel model)
        {
            if(!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Some Required Field Is Missing in Model" });
            } 
             _addDbContex.User.Add(model);
           await _addDbContex.SaveChangesAsync();
            return Json(new { success = true });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(UserViewModel model,Guid id)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { sucess = false, message = "Some Required Field Is Missing in Model" });
            }
            var user = _addDbContex.User.Find(id);
            if(user != null)
            {
                user.UserName = model.UserName;
                user.Address = model.Address;
                user.Country = model.Country;
                user.City = model.City;
                user.State = model.State;
                await _addDbContex.SaveChangesAsync();

                return Json(new { success = true });

            }
            return Json(new { sucess = false, message = "Something went wrong." });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var user = _addDbContex.User.ToListAsync();
                if (user != null)
                {
                    return Json(new { data = user, success = true });
                }
                return Json(new { sucess = false, message = "Something went wrong." });
            }
            catch(Exception ex)
            {
                return Json(new { sucess = false, message = "Something went wrong." });
            }
        }
        [HttpGet("id")]
        public async Task<IActionResult> GetById(Guid Id)
        {
            try
            {
                var user = _addDbContex.User.Find(Id);
                if (user != null)
                {
                    return Json(new { data = user, success = true });
                }
                return Json(new { sucess = false, message = "Something went wrong." });
            }
            catch (Exception ex)
            {
                return Json(new { sucess = false, message = "Something went wrong." });
            }
        }
        [HttpDelete]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var user = await _addDbContex.User.FirstOrDefaultAsync(x => x.Id == Id);
            if(user != null)
            {
                _addDbContex.Remove(user);
                await _addDbContex.SaveChangesAsync();
                return Json(new { success = true });
            }
            return Json(new { success = false });

        }


    }
}
