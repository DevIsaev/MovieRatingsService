using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MovieRatingsService.Application.Models.Admin;
using MovieRatingsService.Application.Service.Abstractions;
using MovieRatingsService.WebHost.Requests.Admin;
using MovieRatingsService.WebHost.Responses.Admin;

namespace MovieRatingsService.WebHost.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class AdminsController(IAdminsApplicationService adminsService, IMapper mapper) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<AdminResponse>))]
        public async Task<IActionResult> GetAllAdmins(CancellationToken cancellationToken)
        {
            var admins = await adminsService.GetAdminsAsync(cancellationToken);
            return Ok(mapper.Map<IEnumerable<AdminResponse>>(admins));
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AdminResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
        public async Task<IActionResult> GetAdminById(Guid id, CancellationToken cancellationToken)
        {
            var admin = await adminsService.GetAdminByIdAsync(id, cancellationToken);
            if (admin is null)
                return NotFound($"Администратор с id:{id} не найден");
            return Ok(mapper.Map<AdminResponse>(admin));
        }

        [HttpGet("by-username/{username}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AdminResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
        public async Task<IActionResult> GetAdminByUsername(string username, CancellationToken cancellationToken)
        {
            var admin = await adminsService.GetAdminByUsernameAsync(username, cancellationToken);
            if (admin is null)
                return NotFound($"Администратор с именем {username} не найден");
            return Ok(mapper.Map<AdminResponse>(admin));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(AdminResponse))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateAdmin(CreateAdminRequest request, CancellationToken cancellationToken)
        {
            var model = mapper.Map<CreateAdminModel>(request);
            var created = await adminsService.CreateAdminAsync(model, cancellationToken);
            if (created is null)
                return BadRequest("Администратор не может быть создан");

            var response = mapper.Map<AdminResponse>(created);
            return CreatedAtAction(nameof(GetAdminById), new { id = response.Id }, response);
        }

        [HttpPut("{id:guid}/permissions")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
        public async Task<IActionResult> UpdateAdminPermissions(
            Guid id, UpdateAdminPermissionsRequest request, CancellationToken cancellationToken)
        {
            var updated = await adminsService.UpdateAdminPermissionsAsync(id, request.Permissions, cancellationToken);
            if (!updated)
                return NotFound($"Администратор с id:{id} не найден");
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
        public async Task<IActionResult> DeleteAdmin(Guid id, CancellationToken cancellationToken)
        {
            var deleted = await adminsService.DeleteAdminAsync(id, cancellationToken);
            if (!deleted)
                return NotFound($"Администратор с id:{id} не найден");
            return NoContent();
        }
    }
}