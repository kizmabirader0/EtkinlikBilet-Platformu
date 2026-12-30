namespace EtkinlikBilet.Api.Managers;

public sealed class KuralHatasi(string mesaj, int kod = 400) : Exception(mesaj)
{
    public int Kod { get; } = kod;
}
