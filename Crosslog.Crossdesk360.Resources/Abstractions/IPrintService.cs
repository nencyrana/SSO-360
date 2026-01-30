using Refit;

namespace Crosslog.Crossdesk360.Resources
{
    public interface IPrintService
    {
        [Post("/Printer.asmx?op=PrintContent")]
        Task<HttpResponseMessage> PrintContent([Body] StringContent body);
    }
}
