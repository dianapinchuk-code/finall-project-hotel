using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Rooms.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("rooms")]
public class RoomsController(ISender sender, IRoomQueries roomQueries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RoomDto>>> GetAll(CancellationToken cancellationToken)
    {
        var rooms = await roomQueries.GetAllAsync(cancellationToken);
        return Ok(rooms.Select(RoomDto.FromDomainModel).ToList());
    }

    [HttpPost]
    public async Task<ActionResult<RoomDto>> Create(
        [FromBody] CreateRoomDto request,
        CancellationToken cancellationToken)
    {
        var command = new CreateRoomCommand
        {
            Title = request.Title,
            Description = request.Description,
            CategoryIds = request.CategoryIds,
            Floor = request.Attributes?.Floor,
            Capacity = request.Attributes?.Capacity,
            ViewType = request.Attributes?.ViewType
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<RoomDto>>(
            r => Created($"/rooms/{r.Id.Value}", RoomDto.FromDomainModel(r)),
            e => e.ToObjectResult());
    }

    [HttpPut]
    public async Task<ActionResult<RoomDto>> Update(
        [FromBody] UpdateRoomDto request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateRoomCommand
        {
            RoomId = request.Id,
            Title = request.Title,
            Description = request.Description,
            CategoryIds = request.CategoryIds,
            Floor = request.Attributes?.Floor,
            Capacity = request.Attributes?.Capacity,
            ViewType = request.Attributes?.ViewType
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<RoomDto>>(
            r => Ok(RoomDto.FromDomainModel(r)),
            e => e.ToObjectResult());
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var command = new DeleteRoomCommand
        {
            RoomId = id
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            _ => NoContent(),
            e => e.ToObjectResult());
    }

    [HttpPost("{id:guid}/images")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<RoomImageDto>> UploadImage(
        [FromRoute] Guid id,
        IFormFile? file,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            ModelState.AddModelError(nameof(id), "Room id must not be empty.");
            return ValidationProblem(ModelState);
        }

        if (file is null || file.Length == 0)
        {
            ModelState.AddModelError(nameof(file), "Image file is required and cannot be empty.");
            return ValidationProblem(ModelState);
        }

        await using var stream = file.OpenReadStream();

        var command = new UploadRoomImageCommand
        {
            RoomId = id,
            OriginalName = file.FileName,
            Content = stream
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<RoomImageDto>>(
            img => Created($"/rooms/{id}/images/{img.Id.Value}", RoomImageDto.FromDomainModel(img)),
            e => e.ToObjectResult());
    }
}