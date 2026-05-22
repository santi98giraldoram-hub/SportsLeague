using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using SportsLeague.Domain.Entities;
using SportsLeague.Domain.Interfaces.Repositories;
using SportsLeague.Domain.Interfaces.Services;

namespace SportsLeague.Domain.Services;

public class SponsorService : ISponsorService
{
    private readonly ISponsorRepository _sponsorRepository;
    private readonly ITournamentSponsorRepository _tournamentSponsorRepository;
    private readonly ITournamentRepository _tournamentRepository;
    private readonly ILogger<SponsorService> _logger;

    public SponsorService(
        ISponsorRepository sponsorRepository,
        ITournamentSponsorRepository tournamentSponsorRepository,
        ITournamentRepository tournamentRepository,
        ILogger<SponsorService> logger)
    {
        _sponsorRepository = sponsorRepository;
        _tournamentSponsorRepository = tournamentSponsorRepository;
        _tournamentRepository = tournamentRepository;
        _logger = logger;
    }

    // ═══ CRUD ═══

    public async Task<IEnumerable<Sponsor>> GetAllAsync()
    {
        return await _sponsorRepository.GetAllAsync();
    }

    public async Task<Sponsor?> GetByIdAsync(int id)
    {
        return await _sponsorRepository.GetByIdAsync(id);
    }

    public async Task<Sponsor> CreateAsync(Sponsor sponsor)
    {
        ValidateEmail(sponsor.ContactEmail);

        if (await _sponsorRepository.ExistsByNameAsync(sponsor.Name))
            throw new InvalidOperationException(
                $"Ya existe un patrocinador con el nombre '{sponsor.Name}'");

        _logger.LogInformation("Creating sponsor: {Name}", sponsor.Name);
        return await _sponsorRepository.CreateAsync(sponsor);
    }

    public async Task UpdateAsync(int id, Sponsor sponsor)

    {
        var existing = await _sponsorRepository.GetByIdAsync(id);
        if (existing == null)
            throw new KeyNotFoundException(
                $"No se encontró el patrocinador con ID {id}");

        ValidateEmail(sponsor.ContactEmail);

        if (await _sponsorRepository.ExistsByNameExcludingIdAsync(sponsor.Name, id))
            throw new InvalidOperationException(
                $"Ya existe otro patrocinador con el nombre '{sponsor.Name}'");

        _logger.LogInformation("Updating sponsor {Id}: {Name}", id, sponsor.Name);
        sponsor.Id = id;
        await _sponsorRepository.UpdateAsync(sponsor);

    }








    public async Task DeleteAsync(int id)
    {
        var exists = await _sponsorRepository.ExistsAsync(id);
        if (!exists)
            throw new KeyNotFoundException(
                $"No se encontró el patrocinador con ID {id}");

        _logger.LogInformation("Deleting sponsor {Id}", id);
        await _sponsorRepository.DeleteAsync(id);
    }

    // ═══ Vinculación con torneos ═══

    public async Task<TournamentSponsor> LinkToTournamentAsync(int sponsorId, TournamentSponsor link)
    {
        var sponsor = await _sponsorRepository.GetByIdAsync(sponsorId);
        if (sponsor == null)
            throw new KeyNotFoundException(
                $"No se encontró el patrocinador con ID {sponsorId}");

        var tournament = await _tournamentRepository.GetByIdAsync(link.TournamentId);
        if (tournament == null)
            throw new KeyNotFoundException(
                $"No se encontró el torneo con ID {link.TournamentId}");

        if (link.ContractAmount <= 0)
            throw new InvalidOperationException(
                "El monto del contrato debe ser mayor a 0");

        var existing = await _tournamentSponsorRepository
            .GetByTournamentAndSponsorAsync(link.TournamentId, sponsorId);
        if (existing != null)
            throw new InvalidOperationException(
                $"El patrocinador '{sponsor.Name}' ya está vinculado al torneo '{tournament.Name}'");

        link.SponsorId = sponsorId;
        link.JoinedAt = DateTime.UtcNow;

        _logger.LogInformation(
            "Linking sponsor {SponsorId} to tournament {TournamentId} — amount: {Amount}",
            sponsorId, link.TournamentId, link.ContractAmount);

        return await _tournamentSponsorRepository.CreateAsync(link);
    }

    public async Task<IEnumerable<TournamentSponsor>> GetTournamentsBySponsorAsync(int sponsorId)
    {
        var exists = await _sponsorRepository.ExistsAsync(sponsorId);
        if (!exists)
            throw new KeyNotFoundException(
                $"No se encontró el patrocinador con ID {sponsorId}");

        return await _tournamentSponsorRepository.GetBySponsorIdAsync(sponsorId);
    }

    public async Task UnlinkFromTournamentAsync(int sponsorId, int tournamentId)
    {
        var link = await _tournamentSponsorRepository
            .GetByTournamentAndSponsorAsync(tournamentId, sponsorId);

        if (link == null)
            throw new KeyNotFoundException(
                $"El patrocinador {sponsorId} no está vinculado al torneo {tournamentId}");

        _logger.LogInformation(
            "Unlinking sponsor {SponsorId} from tournament {TournamentId}",
            sponsorId, tournamentId);

        await _tournamentSponsorRepository.DeleteAsync(link.Id);
    }

    // ═══ Helper privado ═══

    private static void ValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new InvalidOperationException("El email de contacto es requerido");

        var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);

        if (!emailRegex.IsMatch(email))
            throw new InvalidOperationException(
                $"El email '{email}' no tiene un formato válido");
    }
}
