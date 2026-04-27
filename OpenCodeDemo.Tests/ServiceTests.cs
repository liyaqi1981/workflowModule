using FluentAssertions;
using OpenCodeDemo.Services;
using OpenCvSharp;
using System.IO;

namespace OpenCodeDemo.Tests;

public class ImageDataStoreTests
{
    public ImageDataStoreTests()
    {
        ImageDataStore.Instance.Clear();
    }

    [Fact]
    public void Store_WithValidImage_StoresData()
    {
        var imageData = new ImageData { Width = 100, Height = 100, Type = "CV_8UC3", Channels = 3 };

        ImageDataStore.Instance.Store("step1", "GetData", imageData);

        var result = ImageDataStore.Instance.Get("step1");
        result.Should().NotBeNull();
        result!.Width.Should().Be(100);
        result.Height.Should().Be(100);
    }

    [Fact]
    public void Store_WithNullImage_RemovesEntry()
    {
        var imageData = new ImageData { Width = 100, Height = 100 };
        ImageDataStore.Instance.Store("step1", "GetData", imageData);

        ImageDataStore.Instance.Store("step1", "GetData", null);

        ImageDataStore.Instance.Get("step1").Should().BeNull();
    }

    [Fact]
    public void Get_WithNonExistentKey_ReturnsNull()
    {
        var result = ImageDataStore.Instance.Get("nonexistent");

        result.Should().BeNull();
    }

    [Fact]
    public void GetStepIds_ReturnsAllStoredKeys()
    {
        ImageDataStore.Instance.Store("step1", "GetData", new ImageData { Width = 100, Height = 100 });
        ImageDataStore.Instance.Store("step2", "ImageProcess", new ImageData { Width = 200, Height = 200 });

        var ids = ImageDataStore.Instance.GetStepIds();

        ids.Should().HaveCount(2);
        ids.Should().Contain("step1");
        ids.Should().Contain("step2");
    }

    [Fact]
    public void GetStepIdsByType_FiltersCorrectly()
    {
        ImageDataStore.Instance.Store("step1", "GetData", new ImageData { Width = 100, Height = 100 });
        ImageDataStore.Instance.Store("step2", "ImageProcess", new ImageData { Width = 200, Height = 200 });
        ImageDataStore.Instance.Store("step3", "GetData", new ImageData { Width = 300, Height = 300 });

        var ids = ImageDataStore.Instance.GetStepIdsByType("GetData");

        ids.Should().HaveCount(2);
        ids.Should().Contain("step1");
        ids.Should().Contain("step3");
    }

    [Fact]
    public void GetStepIdsByType_WithMultipleTypes_ReturnsMatching()
    {
        ImageDataStore.Instance.Store("step1", "GetData", new ImageData { Width = 100, Height = 100 });
        ImageDataStore.Instance.Store("step2", "ImageProcess", new ImageData { Width = 200, Height = 200 });

        var ids = ImageDataStore.Instance.GetStepIdsByType("GetData", "ImageProcess");

        ids.Should().HaveCount(2);
    }

    [Fact]
    public void Clear_RemovesAllEntries()
    {
        ImageDataStore.Instance.Store("step1", "GetData", new ImageData { Width = 100, Height = 100 });
        ImageDataStore.Instance.Store("step2", "ImageProcess", new ImageData { Width = 200, Height = 200 });

        ImageDataStore.Instance.Clear();

        ImageDataStore.Instance.GetStepIds().Should().BeEmpty();
    }

    [Fact]
    public void Store_OverwritesExistingData()
    {
        var image1 = new ImageData { Width = 100, Height = 100 };
        var image2 = new ImageData { Width = 200, Height = 200 };
        ImageDataStore.Instance.Store("step1", "GetData", image1);

        ImageDataStore.Instance.Store("step1", "GetData", image2);

        var result = ImageDataStore.Instance.Get("step1");
        result!.Width.Should().Be(200);
        result.Height.Should().Be(200);
    }
}

public class ImageDataTests
{
    [Fact]
    public void ToMat_WithEmptyData_ReturnsEmptyMat()
    {
        var imageData = new ImageData { Data = Array.Empty<byte>() };

        using var mat = imageData.ToMat();

        mat.Empty().Should().BeTrue();
    }

    [Fact]
    public void ToMat_WithNullData_ReturnsEmptyMat()
    {
        var imageData = new ImageData { Data = null! };

        using var mat = imageData.ToMat();

        mat.Empty().Should().BeTrue();
    }

}

public class ServiceRegistryTests
{
    private readonly ServiceRegistry _registry;

    public ServiceRegistryTests()
    {
        var log = new LogService();
        _registry = new ServiceRegistry(log);
    }

    [Fact]
    public void GetPGService_WithValidModel_ReturnsService()
    {
        var service = _registry.GetPGService("SimPG-V1");

        service.Should().NotBeNull();
        service.Model.Should().Be("SimPG-V1");
    }

    [Fact]
    public void GetPGService_WithUnknownModel_ReturnsFirstService()
    {
        var service = _registry.GetPGService("Unknown");

        service.Should().NotBeNull();
        service.Model.Should().Be("SimPG-V1");
    }

    [Fact]
    public void GetCameraService_WithValidModel_ReturnsService()
    {
        var service = _registry.GetCameraService("SimCamera-V1");

        service.Should().NotBeNull();
        service.Model.Should().Be("SimCamera-V1");
    }

    [Fact]
    public void GetCameraService_WithUnknownModel_ReturnsFirstService()
    {
        var service = _registry.GetCameraService("Unknown");

        service.Should().NotBeNull();
        service.Model.Should().Be("SimCamera-V1");
    }

    [Fact]
    public void GetAlgorithmService_WithValidName_ReturnsService()
    {
        var service = _registry.GetAlgorithmService("BlobDetect");

        service.Should().NotBeNull();
        service.Name.Should().Be("BlobDetect");
    }

    [Fact]
    public void GetAlgorithmService_WithUnknownName_ReturnsFirstService()
    {
        var service = _registry.GetAlgorithmService("Unknown");

        service.Should().NotBeNull();
    }

    [Fact]
    public void GetAvailablePGModels_ReturnsAllModels()
    {
        var models = _registry.GetAvailablePGModels();

        models.Should().HaveCount(2);
        models.Should().Contain("SimPG-V1");
        models.Should().Contain("SimPG-V2");
    }

    [Fact]
    public void GetAvailableCameraModels_ReturnsAllModels()
    {
        var models = _registry.GetAvailableCameraModels();

        models.Should().HaveCount(5);
        models.Should().Contain("SimCamera-V1");
        models.Should().Contain("SimCamera-V2");
        models.Should().Contain("Camera-CV_Q");
        models.Should().Contain("Camera-CV_BV");
        models.Should().Contain("Camera-CV_LV");
    }

    [Fact]
    public void GetAvailableAlgorithms_ReturnsAllAlgorithms()
    {
        var algorithms = _registry.GetAvailableAlgorithms();

        algorithms.Should().HaveCount(4);
        algorithms.Should().Contain("BlobDetect");
        algorithms.Should().Contain("EdgeMatch");
        algorithms.Should().Contain("TemplateMatch");
        algorithms.Should().Contain("SaveImage");
    }
}