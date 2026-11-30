using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PreEnrolement.Api.Data;
using PreEnrolement.Api.Models;
using PreEnrolement.Shared;

namespace PreEnrolement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PreenrolementsController : ControllerBase
{
    private readonly AppDbContext _context;

    public PreenrolementsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<PreenrolementReponseDto>> Creer([FromBody] CreerPreenrolementDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nom) || string.IsNullOrWhiteSpace(dto.Prenoms))
        {
            return BadRequest(new { message = "Le nom et les prénoms sont obligatoires." });
        }

        var dateDelivrance = DateOnly.FromDateTime(DateTime.UtcNow);
        var dateExpiration = dateDelivrance.AddYears(10);
        var codeDossier = $"PRE-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..6].ToUpper()}";
        var identifiantUnique = $"CMR-{Guid.NewGuid().ToString("N")[..12].ToUpper()}";

        var dossier = new DossierPreenrolement
        {
            CodeDossier = codeDossier,
            IdentifiantUnique = identifiantUnique,
            Nom = dto.Nom.Trim().ToUpperInvariant(),
            Prenoms = dto.Prenoms.Trim(),
            DateNaissance = dto.DateNaissance,
            LieuNaissance = dto.LieuNaissance.Trim(),
            Telephone = dto.Telephone.Trim(),
            Sexe = dto.Sexe.Trim().ToUpperInvariant(),
            Taille = dto.Taille.Trim(),
            Profession = dto.Profession.Trim(),
            Pere = dto.Pere.Trim(),
            Mere = dto.Mere.Trim(),
            Adresse = dto.Adresse.Trim(),
            PhotoDonnees = dto.PhotoDonnees,
            Statut = "SOUMIS",
            DateDelivrance = dateDelivrance,
            DateExpiration = dateExpiration,
            DateCreation = DateTime.UtcNow
        };

        _context.Dossiers.Add(dossier);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(ObtenirParCode), new { code = dossier.CodeDossier }, MapToDto(dossier));
    }

    [HttpGet("{code}")]
    public async Task<ActionResult<PreenrolementReponseDto>> ObtenirParCode(string code)
    {
        var dossier = await _context.Dossiers
            .FirstOrDefaultAsync(d => d.CodeDossier == code.Trim().ToUpperInvariant());

        if (dossier is null)
        {
            return NotFound(new { message = "Aucun dossier trouvé avec ce code." });
        }

        return Ok(MapToDto(dossier));
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PreenrolementReponseDto>>> Lister()
    {
        var dossiers = await _context.Dossiers
            .OrderByDescending(d => d.DateCreation)
            .ToListAsync();

        return Ok(dossiers.Select(MapToDto));
    }

    private static PreenrolementReponseDto MapToDto(DossierPreenrolement d) => new()
    {
        Id = d.Id,
        CodeDossier = d.CodeDossier,
        IdentifiantUnique = d.IdentifiantUnique,
        Nom = d.Nom,
        Prenoms = d.Prenoms,
        DateNaissance = d.DateNaissance,
        LieuNaissance = d.LieuNaissance,
        Telephone = d.Telephone,
        Sexe = d.Sexe,
        Taille = d.Taille,
        Profession = d.Profession,
        Pere = d.Pere,
        Mere = d.Mere,
        Adresse = d.Adresse,
        PhotoDonnees = d.PhotoDonnees,
        Statut = d.Statut,
        DateDelivrance = d.DateDelivrance,
        DateExpiration = d.DateExpiration,
        DateCreation = d.DateCreation
    };
}