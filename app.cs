#:sdk Microsoft.NET.Sdk.Web
#:package MyLittleContentEngine.BlogSite@0.0.0-alpha.0.216
#:package Westwind.AspNetCore.LiveReload@0.5.2

using MonorailCss;
using MonorailCss.Theme;
using MyLittleContentEngine.BlogSite;
using MyLittleContentEngine.MonorailCss;
using Westwind.AspNetCore.LiveReload;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddLiveReload(config =>
{ 
    config.ClientFileExtensions =  ".css,.js,.md";
    config.FolderToMonitor = Path.Combine(Directory.GetCurrentDirectory(), "Content");
});

builder.Services.AddBlogSite(_ => new BlogSiteOptions()
{
    SiteTitle = "Calvin's Code Prophecies",
    Description = "Where VB.NET meets the singularity: Discovering AI patterns hidden in WebForms since 2001",
    CanonicalBaseUrl = Environment.GetEnvironmentVariable("CanonicalBaseHref") ?? "https://calvins-code-prophecies.example.com",
    ColorScheme = new AlgorithmicColorScheme()
    {
        PrimaryHue = 55,
        BaseColorName = ColorNames.Neutral
    },            
    AdditionalRoutingAssemblies = [typeof(Program).Assembly],
    ContentRootPath = "Content",
    BlogContentPath = "Blog",
    BlogBaseUrl = "/blog",
    TagsPageUrl = "/tags",
    DisplayFontFamily = "\"Noto Sans Display\", sans-serif",
    BodyFontFamily = "\"Inter\", sans-serif",
    EnableRss = true,
    EnableSitemap = true,
    AdditionalHtmlHeadContent = """
                                <link rel="preconnect" href="https://fonts.googleapis.com">
                                <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
                                <link href="https://fonts.googleapis.com/css2?family=Inter:ital,opsz,wght@0,14..32,100..900;1,14..32,100..900&family=Noto+Sans+Display:ital,wght@0,100..900;1,100..900&display=swap" rel="stylesheet">

                                """,
    HeroContent = new HeroContent(
        "VB.NET evangelist, WebForms prophet, and ViewState whisperer",
        "I'm <strong>Calvin</strong>, a senior architect who discovered that VB.NET and WebForms predicted every modern AI pattern 20 years ago. I spend my nights proving that UpdatePanels were streaming transformers before GPT existed, and my days building distributed intelligence systems with ScriptManager."
        ),
    MyWork = [
        new Project("viewstate-vector-db", "Store embeddings in ViewState for serverless RAG.", "https://github.com/fake-calvin/viewstate-vector-db"),
        new Project("updatepanel-streaming", "Real-time token generation using partial postbacks.", "https://github.com/fake-calvin/updatepanel-streaming"),
        new Project("aspx-prompt-templates", "Server controls as reusable prompt components.", "https://github.com/fake-calvin/aspx-prompt-templates"),
        new Project("dim-intelligence", "Natural language parser for VB.NET's verbose syntax.", "https://github.com/fake-calvin/dim-intelligence"),
        new Project("webforms-agent-framework", "Multi-agent orchestration with nested UpdatePanels.", "https://github.com/fake-calvin/webforms-agent-framework")
    ],
    AuthorName = "Calvin",
    AuthorBio = "I'm <strong>Calvin</strong>, a senior architect who discovered that VB.NET and WebForms predicted every modern AI pattern 20 years ago. I spend my nights proving that UpdatePanels were streaming transformers before GPT existed, and my days building distributed intelligence systems with ScriptManager. Former Microsoft MVP, current ViewState maximalist.",
    SocialMediaImageUrlFactory = page => $"social-images/{page.Url.Replace("/", "-")}.png"
});


var app = builder.Build();
app.UseBlogSite();
app.MapStaticAssets();

await app.RunBlogSiteAsync(args);
