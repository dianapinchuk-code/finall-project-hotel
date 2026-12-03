using Domain.Rooms;
using FluentValidation;

namespace Api.Dtos;

public record RoomAttributesDto(int? Floor, int? Capacity, string? ViewType)
{
    public static RoomAttributesDto FromDomainModel(RoomAttributes attributes)
        => new(attributes.Floor, attributes.Capacity, attributes.ViewType);

    public RoomAttributes ToDomainModel()
        => new(Floor, Capacity, ViewType);
}

public record RoomImageDto(Guid Id, string OriginalName, Guid RoomId)
{
    public static RoomImageDto FromDomainModel(RoomImage image)
        => new(image.Id.Value, image.OriginalName, image.RoomId.Value);
}

public record RoomDto(
    Guid Id,
    string Title,
    string Description,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    RoomAttributesDto Attributes,
    IReadOnlyList<CategoryDto> Categories,
    IReadOnlyList<RoomImageDto> Images)
{
    public static RoomDto FromDomainModel(Room room)
        => new(
            room.Id.Value,
            room.Title,
            room.Description,
            room.CreatedAt,
            room.UpdatedAt,
            RoomAttributesDto.FromDomainModel(room.Attributes),
            room.Categories
                .Where(rc => rc.Category is not null)
                .Select(rc => CategoryDto.FromDomainModel(rc.Category!))
                .ToList(),
            room.Images
                .Select(RoomImageDto.FromDomainModel)
                .ToList());
}

public record CreateRoomDto(
    string Title,
    string Description,
    IReadOnlyCollection<Guid> CategoryIds,
    RoomAttributesDto? Attributes = null);

public record UpdateRoomDto(
    Guid Id,
    string Title,
    string Description,
    IReadOnlyCollection<Guid> CategoryIds,
    RoomAttributesDto? Attributes = null);

public class CreateRoomDtoValidator : AbstractValidator<CreateRoomDto>
{
    public CreateRoomDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(255);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(500);

        RuleFor(x => x.CategoryIds)
            .NotEmpty();

        RuleForEach(x => x.CategoryIds)
            .NotEmpty();
    }
}

public class UpdateRoomDtoValidator : AbstractValidator<UpdateRoomDto>
{
    public UpdateRoomDtoValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Title)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(255);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(500);

        RuleFor(x => x.CategoryIds)
            .NotEmpty();

        RuleForEach(x => x.CategoryIds)
            .NotEmpty();
    }
}