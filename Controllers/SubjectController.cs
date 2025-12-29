using System.Data;
using System.Threading.Tasks;
using final_revision.DTOsFolder;
using final_revision.Models;
using final_revision.Repositories.Generic;
using final_revision.Repositories.SubjectRepoF;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace final_revision.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectController : ControllerBase
    {
        private readonly SubjectRepo db;

        public SubjectController(SubjectRepo context) 
        {
            db = context;
        }

        [HttpPost]
        public async Task<ActionResult> AddSubject(SubjectDto dto)
        {
            if (dto == null)
                return BadRequest();
            var item = new Subject();
            item.id  = dto.id;
            item.name = dto.namee;
            item.Description = dto.Descriptionn;
            await db.add(item);
            await db.SaveChange();

            return Ok("Added Successfly");
        }
    }
}
