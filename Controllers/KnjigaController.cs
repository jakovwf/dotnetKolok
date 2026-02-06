using webProg.Data;
using webProg.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace webProg.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class KnjigaController : ControllerBase
    {
        private readonly AppDBContext conntext;

        public KnjigaController(AppDBContext context)
        {
            conntext = context;
        }


        
    }
}