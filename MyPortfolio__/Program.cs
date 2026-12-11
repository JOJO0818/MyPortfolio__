
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.FileProviders;
using Microsoft.AspNetCore.StaticFiles;
using System.IO;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

// docsフォルダーの場所
var docsPath = Path.Combine(
    app.Environment.ContentRootPath,
    "docs"
);

// docsフォルダーを公開
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(docsPath),
    RequestPath = "/docs",

    // HTMLの文字コードをUTF-8に指定
    OnPrepareResponse = context =>
    {
        if (Path.GetExtension(context.File.Name)
            .Equals(".html", StringComparison.OrdinalIgnoreCase))
        {
            context.Context.Response.ContentType =
                "text/html; charset=utf-8";
        }
    }
});

// テスト用
app.MapGet("/test", () => "Portfolio is working!");

app.Run();
