using DBOperationWithEFCoreApp.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DBOperationWithEFCoreApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DesignationController : ControllerBase
    {
        private readonly AppDBContext _appdbcontext;
        public DesignationController(AppDBContext appdbcontext)
        {
            this._appdbcontext = appdbcontext;
        }

        [HttpGet("")]
        public async Task<IActionResult> GetDesignations()
        {
			// var designations = _appdbcontext.Designations.ToList();
			//var designations =  (from d in _appdbcontext.Designations
									  //select d).ToList();
			var designations = await (from d in _appdbcontext.Designations
                              select d).ToListAsync();

							
                            
			return Ok(designations);
        }
		[HttpGet("{Id}")]
		public async Task<IActionResult> GetDesignationsasync([FromRoute]int Id)
		{
			// var designations = _appdbcontext.Designations.ToList();
			//var designations =  (from d in _appdbcontext.Designations
			//select d).ToList();
			var designations = await  _appdbcontext.Designations.FindAsync(Id);

			return Ok(designations);
		}
	}
}
