using Microsoft.VisualStudio.TestTools.UnitTesting;
using HtmlTemplater;
using MiniHttpServer.Framework.Content;

namespace MiniHttpServer.Framework.UnitTests;

[TestClass]
public class WikiAndOrmTests
{
    [TestMethod]
    public void TemplateRenderer_ReplacesPropertiesAndEncodesHtml()
    {
        var renderer = new HtmlTemplateRenderer();
        string result = renderer.RenderFromString("<h1>${model.Title}</h1>", new { Title = "<Грешочки>" });
        Assert.AreEqual("<h1>&lt;Грешочки&gt;</h1>", result);
    }

    [TestMethod]
    public void TemplateRenderer_RendersConditionAndCollection()
    {
        var renderer = new HtmlTemplateRenderer();
        string template = "$if(model.HasRules)<ul>$foreach(model.Rules)<li>$item.Title</li>$endforeach</ul>$else<p>Нет правил</p>$endif";
        var model = new { HasRules = true, Rules = new[] { new { Title = "Порча" }, new { Title = "Нимб" } } };
        string result = renderer.RenderFromString(template, model);
        StringAssert.Contains(result, "<li>Порча</li>");
        StringAssert.Contains(result, "<li>Нимб</li>");
    }

    [TestMethod]
    public void TemplateRenderer_RendersFileAndOutputFile()
    {
        var renderer = new HtmlTemplateRenderer();
        string directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        string input = Path.Combine(directory, "input.html");
        string output = Path.Combine(directory, "output.html");
        File.WriteAllText(input, "<p>${model.Name}</p>");
        string result = renderer.RenderToFile(input, output, new { Name = "Wiki" });
        Assert.AreEqual("<p>Wiki</p>", result);
        Assert.AreEqual(result, File.ReadAllText(output));
        Directory.Delete(directory, true);
    }

    [TestMethod]
    public void HttpEngine_ResolvesStaticFileContentTypes()
    {
        Assert.AreEqual("text/html; charset=utf-8", MimeTypeProvider.Get(".html"));
        Assert.AreEqual("text/css; charset=utf-8", MimeTypeProvider.Get(".css"));
        Assert.AreEqual("text/javascript; charset=utf-8", MimeTypeProvider.Get(".js"));
    }

    [TestMethod]
    public void OrmContext_RejectsEmptyConnectionString() => Assert.ThrowsException<ArgumentException>(() => new OrmContext(" "));

    [TestMethod]
    public async Task OrmContext_RejectsInvalidTableNameBeforeConnecting()
    {
        var orm = new OrmContext("Host=localhost;Database=orisdb;Username=wiki;Password=secret");
        await Assert.ThrowsExceptionAsync<ArgumentException>(() => orm.GetAllAsync<object>("Bad-Table"));
    }
}
