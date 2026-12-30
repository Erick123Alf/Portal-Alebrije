using System.Resources;
using BenchmarkDotNet.Attributes;
using Microsoft.VSDiagnostics;
using Portal_Alebrije;

[CPUUsageDiagnoser]
public class ResourceLoadingBenchmark
{
    private const string ResourceName = "Lugares-turi\u0301sticos-en-Me\u0301xico-segu\u0301n-tu-personalidad-1-1280x720";
    private ResourceManager resourceManager;
    [GlobalSetup]
    public void Setup()
    {
        resourceManager = new ResourceManager("Portal_Alebrije.Properties.Resources", typeof(Splash).Assembly);
        resourceManager.GetObject(ResourceName);
    }

    [Benchmark(Baseline = true)]
    public object CachedResourceLookup()
    {
        return resourceManager.GetObject(ResourceName);
    }

    [IterationSetup(Target = nameof(ColdResourceLookup))]
    public void ClearResourceCache()
    {
        resourceManager.ReleaseAllResources();
    }

    [Benchmark]
    public object ColdResourceLookup()
    {
        return resourceManager.GetObject(ResourceName);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        resourceManager.ReleaseAllResources();
    }
}