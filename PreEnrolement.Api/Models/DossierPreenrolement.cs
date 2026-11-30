namespace PreEnrolement.Api.Models;

public class DossierPreenrolement
{
    public int Id { get; set; }
    public string CodeDossier { get; set; } = string.Empty;
    public string IdentifiantUnique { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string Prenoms { get; set; } = string.Empty;
    public DateOnly DateNaissance { get; set; }
    public string LieuNaissance { get; set; } = string.Empty;
    public string Telephone { get; set; } = string.Empty;
    public string Sexe { get; set; } = string.Empty;
    public string Taille { get; set; } = string.Empty;
    public string Profession { get; set; } = string.Empty;
    public string Pere { get; set; } = string.Empty;
    public string Mere { get; set; } = string.Empty;
    public string Adresse { get; set; } = string.Empty;
    public string PhotoDonnees { get; set; } = string.Empty;
    public string Statut { get; set; } = "SOUMIS";
    public DateOnly DateDelivrance { get; set; }
    public DateOnly DateExpiration { get; set; }
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;
}