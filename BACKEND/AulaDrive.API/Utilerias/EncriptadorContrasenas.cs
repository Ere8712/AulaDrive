namespace AulaDrive.API.Utilerias;

public static class EncriptadorContrasenas
{
    public static string Hashear(string contrasena) =>
        BCrypt.Net.BCrypt.HashPassword(contrasena);

    public static bool Verificar(string contrasenaPlana, string contrasenaHash) =>
        BCrypt.Net.BCrypt.Verify(contrasenaPlana, contrasenaHash);
}