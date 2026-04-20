#addin nuget:?package=Cake.Npm&version=5.0.0

var jsInputSrc = new DirectoryPath("src/js");
var jsOutputSrc = new DirectoryPath("dist/js");

var cssInputSrc = new DirectoryPath("src/css");
var cssOutputSrc = new DirectoryPath("dist/css");

var webInputSrc = new DirectoryPath("src/web");
var webCssSrc = new DirectoryPath("src/web/wwwroot/css");
var webJsSrc = new DirectoryPath("src/web/wwwroot/js");
var dist = new DirectoryPath("dist");

var configuration = Argument("configuration", "Debug");
var target = Argument("target", "Build");

Task ("Build TS").Does(() =>
{
    NpmRunScript("build");
    CopyFiles(jsInputSrc + "/*.ts", jsOutputSrc);
    CopyFiles(cssInputSrc + "/*.ts", cssOutputSrc);
});

Task ("Build Web")
    .Does(() =>
{    
    CopyFiles(jsOutputSrc + "/*.*", webJsSrc);
    CopyFiles(cssOutputSrc + "/*.*", webCssSrc);
    
    Console.WriteLine(cssOutputSrc);
    Console.WriteLine(webCssSrc);

    var projectFile = "./src/web/web.csproj";
    DotNetBuild(projectFile, new DotNetBuildSettings
    {
        Configuration = configuration,
    });
});


Task("Build")
    .IsDependentOn("Build TS")
    .IsDependentOn("Build Web")
    .Does(() =>
{
    // Copy now the stuff together
});

Task("Run")
    .IsDependentOn("Build")
    .Does(() =>
{
    DotNetRun("./src/web/web.csproj", new DotNetRunSettings
    {
        Configuration = configuration,
    });
});


Task("Package")
    .IsDependentOn("Build")
    .IsDependentOn("Package-Only")
    .Does(() =>
    {
        NpmPack();
    });

Task("Publish")
    .IsDependentOn("Package")
    .Does(() =>
    {
        NpmPublish(
            new NpmPublishSettings
            {
                Access = NpmPublishAccess.Public
            }
        );
    });

Task("Package-Only")
    .Does(() =>
    {
        NpmPack();
    });

RunTarget(target);