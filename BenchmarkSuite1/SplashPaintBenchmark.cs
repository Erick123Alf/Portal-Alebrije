using System;
using System.Drawing;
using System.Windows.Forms;
using BenchmarkDotNet.Attributes;
using Portal_Alebrije;
using Microsoft.VSDiagnostics;

[CPUUsageDiagnoser]
public class SplashPaintBenchmark
{
    private ExposedSplash splash;
    private Bitmap surface;
    private Graphics graphics;
    private PaintEventArgs paintEventArgs;
    [GlobalSetup]
    public void Setup()
    {
        splash = new ExposedSplash();
        surface = new Bitmap(800, 450);
        graphics = Graphics.FromImage(surface);
        paintEventArgs = new PaintEventArgs(graphics, new Rectangle(0, 0, 800, 450));
    }

    [Benchmark]
    public void PaintSplashBackground()
    {
        splash.RenderBackground(paintEventArgs);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        paintEventArgs.Dispose();
        graphics.Dispose();
        surface.Dispose();
        splash.Dispose();
    }

    private sealed class ExposedSplash : Splash
    {
        public void RenderBackground(PaintEventArgs e)
        {
            base.OnPaintBackground(e);
        }
    }
}