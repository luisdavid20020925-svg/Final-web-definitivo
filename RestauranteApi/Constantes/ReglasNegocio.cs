namespace RestauranteApi.Constantes;

public static class ReglasNegocio
{
    // Una mesa no puede tener dos reservas confirmadas con menos de 2 horas de diferencia
    public const int MinutosEntreReservas = 120;
}
