using DriveMate.Application.Common;
using DriveMate.Application.Interfaces.Persistence;
using DriveMate.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace DriveMate.Api.Controllers;

[ApiController]
[Route("api/admin/catalog")]
[Authorize(Roles = "SuperAdmin,ContentAdmin")]
public class AdminCatalogController : ControllerBase
{
    private readonly IUnitOfWork _uow;

    public AdminCatalogController(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public record CatalogImportModel(
        string Brand,
        string Model,
        Dictionary<string, string>? Specs,
        List<string>? Tags);

    [HttpPost("import")]
    public async Task<IActionResult> Import([FromBody] IEnumerable<CatalogImportModel> items, CancellationToken cancellationToken)
    {
        var brandRepo = _uow.Repository<Brand>();
        var modelRepo = _uow.Repository<Model>();
        var specRepo = _uow.Repository<ModelSpec>();
        var tagRepo = _uow.Repository<ModelTag>();

        foreach (var item in items)
        {
            var brand = await brandRepo.FirstOrDefaultAsync(b => b.Name == item.Brand, cancellationToken)
                        ?? new Brand { Name = item.Brand };

            if (brand.Id == 0)
            {
                await brandRepo.AddAsync(brand, cancellationToken);
                await _uow.SaveChangesAsync(cancellationToken);
            }

            var model = await modelRepo.FirstOrDefaultAsync(m => m.BrandId == brand.Id && m.Name == item.Model, cancellationToken)
                        ?? new Model { BrandId = brand.Id, Name = item.Model };

            if (model.Id == 0)
            {
                await modelRepo.AddAsync(model, cancellationToken);
                await _uow.SaveChangesAsync(cancellationToken);
            }

            if (item.Specs != null)
            {
                foreach (var spec in item.Specs)
                {
                    await specRepo.AddAsync(new ModelSpec
                    {
                        ModelId = model.Id,
                        Key = spec.Key,
                        Value = spec.Value
                    }, cancellationToken);
                }
            }

            if (item.Tags != null)
            {
                foreach (var tag in item.Tags)
                {
                    await tagRepo.AddAsync(new ModelTag
                    {
                        ModelId = model.Id,
                        Tag = tag
                    }, cancellationToken);
                }
            }
        }

        await _uow.SaveChangesAsync(cancellationToken);
        return Ok(ApiResponse<string>.Ok("Import completed"));
    }
}




