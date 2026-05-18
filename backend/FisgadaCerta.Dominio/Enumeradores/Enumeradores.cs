namespace FisgadaCerta.Dominio.Enumeradores
{
    public enum TipoUsuario
    {
        Administrador = 1,
        Usuario = 2
    }

    public enum NivelPescador
    {
        Iniciante    = 1,
        Amador       = 2,
        Profissional = 3
    }

    public enum NivelDica
    {
        Iniciante = 1,
        Intermediario = 2,
        Avancado = 3
    }

    public enum FaseLua
    {
        LuaNova = 1,
        QuartoCrescente = 2,
        LuaCheia = 3,
        QuartoMinguante = 4
    }

    public enum CondicaoClima
    {
        Ensolarado = 1,
        Nublado = 2,
        Chuvoso = 3,
        Tempestade = 4,
        Parcialmente_Nublado = 5
    }
}
