using ClinicManagement.Dtos.Doctor;
using ClinicManagement.Services.Interface;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Controllers
{
    [ApiController]
    [Route("Api/[Controller]")]
    public class DoctorsController(IDoctorServices Services) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DoctorsDto>>> GetAll(CancellationToken ct = default)
        {
            var doctors = await Services.GetAll(ct);
            return Ok(doctors);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public async Task<ActionResult<DoctorsDto>> GetById(int id,CancellationToken ct = default)
        {
            var doctors = await Services.GetById(id,ct);
            if (doctors is null) return NotFound();
            return Ok(doctors);
        }
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status201Created)]

        public async Task<ActionResult<DoctorsDto>> Create(CreateDctorDto dto,CancellationToken ct = default)
        {
            var doctors = await Services.Create( dto,ct);
            return CreatedAtAction(nameof(GetById), new { id = doctors.Id }, doctors);
        }
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]


        [HttpPut("{id:int}")]

        public async Task<ActionResult<DoctorsDto>> Update(int id ,UpdateDctorDto dto, CancellationToken ct = default)
        {
            var doctors = await Services.UpDate(id,dto, ct);
            if (!doctors ) return NotFound();
            return NoContent();

         }
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]


        [HttpDelete("{id:int}")]

        public async Task<ActionResult<DoctorsDto>> delete(int id,  CancellationToken ct = default)
        {
            var doctors = await Services.Delete(id, ct);
            if (!doctors) return NotFound();
            return NoContent();

        }
    }
}
