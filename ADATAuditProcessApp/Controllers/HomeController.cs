using ADATAuditProcessApp.DBModels;
using ADATAuditProcessApp.Repository.Definitions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ADATAuditProcessApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        private readonly IHomeRepository _homeRepository;
        public HomeController(IHomeRepository homeRepository)
        {
            _homeRepository = homeRepository ??
                throw new ArgumentNullException(nameof(_homeRepository));
        }

        //[HttpGet]
        //[Route("GetMenuItems")]
        //public IActionResult GetMenuItems()
        //{
        //    try
        //    {
        //        return Ok(_homeRepository.GetMenuItems());

        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}

        //[HttpPost]            
        //[Route("CreateMenuItem")]
        //public IActionResult CreateMenuItem([FromBody]MenuItem menuItem )
        //{
        //    try
        //    {                
        //        return Ok(_homeRepository.CreateMenuItem(menuItem));
                
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}

        //[HttpPut]
        //[Route("UpdateMenuItem")]
        //public IActionResult updateMenuItem([FromBody] MenuItem menuItem)
        //{
        //    try
        //    {
        //        return Ok(_homeRepository.UpdateMenuItem(menuItem));

        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}

        //[HttpDelete]
        //[Route("DeleteMenuItem")]
        //public IActionResult deleteMenuItem([FromBody] int id)
        //{
        //    try
        //    {
        //        return Ok(_homeRepository.DeleteMenuItem(id));

        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}


    }
}
