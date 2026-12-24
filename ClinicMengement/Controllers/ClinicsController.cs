using ClinicManagement.Dtos.Clinic;
using ClinicManagement.Services.Class;
using ClinicManagement.Services.Interface;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Controllers
{
    [ApiController]
    [Route("Api/[Controller]")]
    public class ClinicsController(IClinicServices services) : Controller
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClinicDto>>> GetAll(CancellationToken ct = default)
        {
            var clinics = await services.GetAllClinics(ct);
            return Ok(clinics);
        }


        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public async Task<ActionResult<ClinicDto>> GetById(int id,CancellationToken ct = default)
        {
            var clinics = await services.GetClinicById(id,ct);
            return Ok(clinics);
        }
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        public async Task<ActionResult<ClinicDto>> Create(CreateClinicDto dto, CancellationToken ct = default)
        {
            var clinic = await services.CreateClinic(dto, ct);
            if (clinic is null) return BadRequest();
            return CreatedAtAction(nameof(GetById), new {id=clinic.Id},clinic);
        }
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        public async Task<ActionResult> Update(int id ,UpdateClinicDto dto, CancellationToken ct = default)
        {
            var clinic = await services.UpDateClinic(id,dto, ct);
            if (!clinic ) return NotFound();
            return NoContent();

        }
        [HttpPatch("{id:int}/Stauts")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        public async Task<ActionResult> ChangeStatus(int id, UpdateClinicStatusDto dto, CancellationToken ct = default)
        {
            var clinic = await services.ChangeStatusAsync(id, dto, ct);
            if (!clinic) return NotFound();
            return NoContent();

        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<ActionResult> Delete(int id, CancellationToken ct = default)
        {
            var clinic = await services.DeleteClinic(id, ct);
            if (!clinic) return NotFound();
            return NoContent();

        }
    }
}
