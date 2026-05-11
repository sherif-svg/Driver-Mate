using System.Security.Claims;
using DriveMate.Application.Common;
using DriveMate.Application.Features.Community.Dtos;
using DriveMate.Application.Interfaces.Persistence;
using DriveMate.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DriveMate.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CommunityController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly IWebHostEnvironment _env;

    public CommunityController(IUnitOfWork uow, IWebHostEnvironment env)
    {
        _uow = uow;
        _env = env;
    }

    [HttpPost]
    public async Task<IActionResult> CreatePost([FromForm] CreatePostDto dto, CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // محاولة تحويل النص الجاي من الموبايل إلى Enum، ولو مبعتوش أو بعت حاجة غلط نخليه Question كافتراضي
        if (!Enum.TryParse<PostType>(dto.PostType, true, out var postTypeEnum))
        {
            postTypeEnum = PostType.Question;
        }

        var post = new Post
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Title = dto.Title,
            Content = dto.Content,
            CreatedAt = DateTime.UtcNow,
            IsFlagged = false,
            IsDeleted = false,
            PostType = postTypeEnum // ربط نوع البوست
        };

        await _uow.Repository<Post>().AddAsync(post, cancellationToken);

        // Handle image uploads
        if (dto.Images != null && dto.Images.Any())
        {
            var uploadPath = Path.Combine(_env.ContentRootPath, "Storage", "Community");
            Directory.CreateDirectory(uploadPath);

            foreach (var image in dto.Images)
            {
                var fileName = $"{Guid.NewGuid()}_{image.FileName}";
                var filePath = Path.Combine(uploadPath, fileName);

                await using var stream = System.IO.File.Create(filePath);
                await image.CopyToAsync(stream, cancellationToken);

                var postImage = new PostImage
                {
                    Id = Guid.NewGuid(),
                    PostId = post.Id,
                    FilePath = filePath
                };
                await _uow.Repository<PostImage>().AddAsync(postImage, cancellationToken);
            }
        }

        await _uow.SaveChangesAsync(cancellationToken);
        return Ok(ApiResponse<object>.Ok(new { post.Id }, "Post created successfully"));
    }

    [HttpGet]
    public async Task<IActionResult> GetPosts(int pageNumber = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var query = _uow.Repository<Post>()
            .Query(p => !p.IsDeleted)
            .Include(p => p.User)
            .Include(p => p.Images)
            .OrderByDescending(p => p.CreatedAt);

        var (items, meta) = await PaginationExtensions.ToPagedAsync(query, pageNumber, pageSize, cancellationToken);

        var result = items.Select(p => new PostSummaryDto(
            p.Id,
            p.Title,
            p.Content,
            p.PostType,
            p.User?.FullName,
            p.CreatedAt,
            p.Images.Count));

        return Ok(ApiResponse<object>.Ok(result, pagination: meta));
    }

    [Authorize(Roles = "SuperAdmin,ContentAdmin")]
    [HttpPost("{id:guid}/flag")]
    public async Task<IActionResult> FlagPost(Guid id, CancellationToken cancellationToken)
    {
        var post = await _uow.Repository<Post>().GetByIdAsync(id, cancellationToken);
        if (post == null)
        {
            return NotFound(ApiResponse<object>.Fail("Post not found"));
        }

        post.IsFlagged = true;
        _uow.Repository<Post>().Update(post);
        await _uow.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<object?>.Ok(null, "Post flagged"));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeletePost(Guid id, CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var post = await _uow.Repository<Post>().GetByIdAsync(id, cancellationToken);
        if (post == null)
        {
            return NotFound(ApiResponse<object>.Fail("Post not found"));
        }

        var isOwner = post.UserId == userId;
        var isModerator = User.IsInRole(nameof(UserRole.SuperAdmin)) || User.IsInRole(nameof(UserRole.ContentAdmin));
        if (!isOwner && !isModerator)
        {
            return Forbid();
        }

        post.IsDeleted = true;
        _uow.Repository<Post>().Update(post);
        await _uow.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<object?>.Ok(null, "Post deleted"));
    }

    public record CreatePostDto(string Title, string Content, string? PostType, List<IFormFile>? Images);
    private static bool TryMapPostType(string? value, out PostType postType, out string? error)
    {
        error = null;
        if (string.IsNullOrWhiteSpace(value))
        {
            postType = PostType.Question;
            return true;
        }

        if (Enum.TryParse<PostType>(value.Trim(), ignoreCase: true, out postType))
        {
            return true;
        }

        postType = default;
        error = "Invalid postType. Use Question, Problem, Tips, Review, or Marketplace.";
        return false;
    }
}
