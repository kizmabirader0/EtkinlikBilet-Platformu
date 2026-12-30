using System.Data;
using EtkinlikBilet.Api.Data;
using EtkinlikBilet.Api.Managers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace EtkinlikBilet.Api.Controllers.Yonetim;

// Bölüm ve koltuk gibi birkaç adımda kaydedilen değişiklikler birlikte tamamlanır.
// Okunan kapasite veya satış durumu işlem bitene kadar başka bir yazmayla değişmemelidir.
public sealed class YonetimIslemi(EtkinlikBiletDbContext db) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (HttpMethods.IsGet(context.HttpContext.Request.Method))
        {
            await next();
            return;
        }
        await using var islem = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var sonuc = await next();
        if (sonuc.Exception is null && !sonuc.Canceled)
            await islem.CommitAsync();
    }
}

public sealed class ApiHatalari : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is KuralHatasi hata)
            context.Result = new ObjectResult(new { hata = hata.Message }) { StatusCode = hata.Kod };
        else if (context.Exception is DbUpdateConcurrencyException ||
                 context.Exception.GetBaseException() is SqlException { Number: 2601 or 2627 or 1205 or 547 })
            context.Result = new ConflictObjectResult(new { hata = "Kayıt çakışması. Güncel bilgileri kontrol edin." });
    }
}
