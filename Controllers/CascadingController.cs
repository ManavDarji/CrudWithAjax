using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;


namespace CrudWithAjax2.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CascadingController : Controller
    {
        private readonly AddDbContex _dbContex;
        public CascadingController(AddDbContex dbContex)
        {
            _dbContex = dbContex;
        }
        // GET api/<ValuesController>/5
        [HttpGet("CountryAll")]
        public async Task<IActionResult> GetAllCountry()
        {
            try
            {
                var country = await _dbContex.Country.ToListAsync();
                if (country != null)
                {
                    return Json(new { success = true, data = country });
                }
                return Json(new { success = false, message = "country is not Identified" });
            }
            catch (Exception ex) 
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("StateBy{countryid}")]
        public async Task<IActionResult> GetState(int countryid)
        {
            try
            {
                var state = await _dbContex.State.Where(x => x.CountryId == countryid).ToListAsync();
                if (state != null)
                {
                    return Json(new { success = true, data = state });
                }
                return Json(new { success = false, message = "state is not Identified" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("CityBy{stateId}")]
        public async Task<IActionResult> GetCity(int stateId)
        {
            try
            {
                var city = await _dbContex.City.Where(x => x.StateId == stateId).ToListAsync();
                if (city != null)
                {
                    return Json(new { success = true, data = city });
                }
                return Json(new { success = false, message = "city is not Identified" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


    }
}
