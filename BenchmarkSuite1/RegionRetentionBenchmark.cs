using System;
using BenchmarkDotNet.Attributes;
using Portal_Alebrije;
using Microsoft.VSDiagnostics;

[CPUUsageDiagnoser]
public class RegionRetentionBenchmark
{
    private ResizeForm1 form1;
    private ResizeAgentes agentes;
    private ResizeClientes clientes;
    private ResizeDestinos destinos;
    private ResizeListaClientes listaClientes;
    private ResizePagos pagos;
    private ResizeReportes reportes;
    private ResizeSplash splash;
    private ResizeViajesNacional viajesNacional;
    private ResizeViajesInternacional viajesInternacional;
    [GlobalSetup]
    public void Setup()
    {
        form1 = new ResizeForm1();
        agentes = new ResizeAgentes();
        clientes = new ResizeClientes();
        destinos = new ResizeDestinos();
        listaClientes = new ResizeListaClientes();
        pagos = new ResizePagos();
        reportes = new ResizeReportes();
        splash = new ResizeSplash();
        viajesNacional = new ResizeViajesNacional();
        viajesInternacional = new ResizeViajesInternacional();
    }

    [Benchmark]
    public void RecreateRegions()
    {
        form1.RefreshRegion();
        agentes.RefreshRegion();
        clientes.RefreshRegion();
        destinos.RefreshRegion();
        listaClientes.RefreshRegion();
        pagos.RefreshRegion();
        reportes.RefreshRegion();
        splash.RefreshRegion();
        viajesNacional.RefreshRegion();
        viajesInternacional.RefreshRegion();
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        form1.Dispose();
        agentes.Dispose();
        clientes.Dispose();
        destinos.Dispose();
        listaClientes.Dispose();
        pagos.Dispose();
        reportes.Dispose();
        splash.Dispose();
        viajesNacional.Dispose();
        viajesInternacional.Dispose();
    }

    private sealed class ResizeForm1 : Form1
    {
        public void RefreshRegion()
        {
            base.OnResize(EventArgs.Empty);
        }
    }

    private sealed class ResizeAgentes : Agentes
    {
        public void RefreshRegion()
        {
            base.OnResize(EventArgs.Empty);
        }
    }

    private sealed class ResizeClientes : Clientes
    {
        public void RefreshRegion()
        {
            base.OnResize(EventArgs.Empty);
        }
    }

    private sealed class ResizeDestinos : Destinos
    {
        public void RefreshRegion()
        {
            base.OnResize(EventArgs.Empty);
        }
    }

    private sealed class ResizeListaClientes : ListaClientes
    {
        public void RefreshRegion()
        {
            base.OnResize(EventArgs.Empty);
        }
    }

    private sealed class ResizePagos : Pagos
    {
        public void RefreshRegion()
        {
            base.OnResize(EventArgs.Empty);
        }
    }

    private sealed class ResizeReportes : Reportes
    {
        public void RefreshRegion()
        {
            base.OnResize(EventArgs.Empty);
        }
    }

    private sealed class ResizeSplash : Splash
    {
        public void RefreshRegion()
        {
            base.OnResize(EventArgs.Empty);
        }
    }

    private sealed class ResizeViajesNacional : ViajesNacional
    {
        public void RefreshRegion()
        {
            base.OnResize(EventArgs.Empty);
        }
    }

    private sealed class ResizeViajesInternacional : ViajesInternacional
    {
        public void RefreshRegion()
        {
            base.OnResize(EventArgs.Empty);
        }
    }
}