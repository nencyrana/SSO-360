namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface ITransfertPaletteService
    {
        public Task MasterPackIdCibleTextChangedAsync(int masterpackIdSource, int masterpackIdCible, CancellationToken cancellationToken = default);
    }
}
