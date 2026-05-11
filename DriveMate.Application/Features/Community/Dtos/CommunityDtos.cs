using DriveMate.Domain.Entities;

namespace DriveMate.Application.Features.Community.Dtos;

public record PostSummaryDto(
    Guid Id,
    string Title,
    string Content,
    PostType PostType,
    string? Author,
    DateTime CreatedAt,
    int ImagesCount);
