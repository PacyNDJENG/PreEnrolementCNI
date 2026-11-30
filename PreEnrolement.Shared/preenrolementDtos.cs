namespace PreEnrolement.Shared;

public class CreerPreenrolementDto
{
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

    // Image encodee en Data URL (ex: "data:image/jpeg;base64,...") ou URL/chemin
    public string PhotoDonnees { get; set; } = string.Empty;
}

public class PreenrolementReponseDto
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
    public string Statut { get; set; } = string.Empty;
    public DateOnly DateDelivrance { get; set; }
    public DateOnly DateExpiration { get; set; }
    public DateTime DateCreation { get; set; }
}