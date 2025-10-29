using minimal_api.Dominio.Enuns;

namespace minimal_api.Dominio.ModelViews;

public record AdministradorModelViews
{
    public int Id { get; set; }
    public string Email { get; set; }
    public string Perfil { get; set; }
}