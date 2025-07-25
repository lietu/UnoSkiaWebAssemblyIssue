using Uno.UI.Hosting;

namespace Example;

internal class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        // TODO: Remove once fixed version is released
        FeatureConfiguration.Rendering.UseOpenGLOnX11 = false;
        
        var host = UnoPlatformHostBuilder.Create()
            .App(() => new App())
            .UseX11()
            .UseLinuxFrameBuffer()
            .UseMacOS()
            .UseWin32()
            .Build();

        host.Run();
    }
}
