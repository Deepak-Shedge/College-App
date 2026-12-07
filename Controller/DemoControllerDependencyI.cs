using System.Reflection.Emit;
using CollegeApp.MyLogging;
using Microsoft.AspNetCore.Mvc;

namespace CollegeApp.Controller
{
    [ApiController]
    [Route("api/[Controller]")]
    public class DemoController : ControllerBase
    {
      

        private readonly IMyLogger _myLogger;


    // Stronly Coupled /tightly coupled technique
        // public DemoController()
        // {
        //     _myLogger= new LogToServerMemory();
        // }

    // Loosly coupled technique
        public DemoController(IMyLogger myLogger)
        {
            _myLogger= myLogger;
            
        }

        [HttpGet]
        public ActionResult Index()
        {
            _myLogger.log("Index methods started");
            
            return Ok();
        }
    }
}