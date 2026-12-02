using AdUberaba.Api.Dtos;
using AdUberaba.Api.Models;
using Aduberaba.Data.Interfaces;

namespace AdUberaba.Api.Services.Congregations;

public sealed class CongregationService : ICongregationService
{
    private readonly ICongregationRepository _congregations;

    public CongregationService(ICongregationRepository congregations)
    {
        _congregations = congregations;
    }

    public async Task<IReadOnlyList<CongregationDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var congregations = await _congregations.GetAllAsync(cancellationToken);
        return congregations.Select(ToDto).ToList();
    }

    public async Task<CongregationDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var congregation = await _congregations.GetByIdAsync(id, cancellationToken);
        return congregation is null ? null : ToDto(congregation);
    }

    public async Task<CongregationDto> CreateAsync(
        CongregationRequest request,
        CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();
        if (await _congregations.NameExistsAsync(name, null, cancellationToken))
            throw new ResourceConflictException("Já existe uma congregação com este nome.");

        var congregation = new Congregation
        {
            Name = name,
            Address = request.Address.Trim(),
            Neighborhood = TrimOrNull(request.Neighborhood),
            City = request.City.Trim(),
            State = request.State.Trim().ToUpperInvariant(),
            Cep = TrimOrNull(request.Cep),
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            Phone = TrimOrNull(request.Phone),
            Responsible = TrimOrNull(request.Responsible),
            ServiceTime = TrimOrNull(request.ServiceTime),
            YoutubeChannel = TrimOrNull(request.YoutubeChannel),
            InstagramAccount = TrimOrNull(request.InstagramAccount),
            IsActive = request.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        await _congregations.AddAsync(congregation, cancellationToken);
        await _congregations.SaveChangesAsync(cancellationToken);
        return ToDto(congregation);
    }

    public async Task<CongregationDto?> UpdateAsync(
        int id,
        CongregationRequest request,
        CancellationToken cancellationToken)
    {
        var congregation = await _congregations.GetTrackedByIdAsync(id, cancellationToken);
        if (congregation is null)
            return null;

        var name = request.Name.Trim();
        if (await _congregations.NameExistsAsync(name, id, cancellationToken))
            throw new ResourceConflictException("Já existe uma congregação com este nome.");

        congregation.Name = name;
        congregation.Address = request.Address.Trim();
        congregation.Neighborhood = TrimOrNull(request.Neighborhood);
        congregation.City = request.City.Trim();
        congregation.State = request.State.Trim().ToUpperInvariant();
        congregation.Cep = TrimOrNull(request.Cep);
        congregation.Latitude = request.Latitude;
        congregation.Longitude = request.Longitude;
        congregation.Phone = TrimOrNull(request.Phone);
        congregation.Responsible = TrimOrNull(request.Responsible);
        congregation.ServiceTime = TrimOrNull(request.ServiceTime);
        congregation.YoutubeChannel = TrimOrNull(request.YoutubeChannel);
        congregation.InstagramAccount = TrimOrNull(request.InstagramAccount);
        congregation.IsActive = request.IsActive;
        congregation.UpdatedAt = DateTime.UtcNow;

        await _congregations.SaveChangesAsync(cancellationToken);

        var result = await _congregations.GetByIdAsync(id, cancellationToken);
        return result is null ? null : ToDto(result);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var congregation = await _congregations.GetTrackedByIdAsync(id, cancellationToken);
        if (congregation is null)
            return false;

        if (await _congregations.HasMembersAsync(id, cancellationToken))
            throw new ResourceConflictException(
                "A congregação possui membros vinculados e não pode ser excluída.");

        _congregations.Remove(congregation);
        await _congregations.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static string? TrimOrNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static CongregationDto ToDto(Congregation congregation) =>
        new(
            congregation.Id,
            congregation.Name,
            congregation.Address,
            congregation.Neighborhood,
            congregation.City,
            congregation.State,
            congregation.Cep,
            congregation.Latitude ?? 0,
            congregation.Longitude ?? 0,
            congregation.Phone ?? string.Empty,
            congregation.Responsible ?? string.Empty,
            congregation.ServiceTime ?? string.Empty,
            congregation.YoutubeChannel,
            congregation.InstagramAccount,
            congregation.MemberCount);
}
