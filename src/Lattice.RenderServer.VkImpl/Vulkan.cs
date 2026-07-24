using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Lattice.Core.Math;
using Lattice.RenderServer_VkImpl.Resources;
using Silk.NET.Core;
using Silk.NET.Core.Native;
using Silk.NET.Vulkan;
using Silk.NET.Vulkan.Extensions.EXT;
using Silk.NET.Vulkan.Extensions.KHR;
using Queue = Silk.NET.Vulkan.Queue;
using Semaphore = Silk.NET.Vulkan.Semaphore;

namespace Lattice.RenderServer_VkImpl;

internal static unsafe partial class Vulkan
{
#if DEBUG
    private const bool EnableValidationLayers = true;
#else
    private const bool EnableValidationLayers = false;
#endif
    
    private const int MaxFramesInFlight = 2;

    internal static Vk Vk = null!;
    private static bool _isInstanceCreated = false;
    internal static Instance Instance;

    private static ExtDebugUtils? _debugUtils;
    private static DebugUtilsMessengerEXT _debugMessenger;
    
    private static readonly string[] ValidationLayers = ["VK_LAYER_KHRONOS_validation"];
    private static readonly string[] DeviceExtensions = [ KhrSwapchain.ExtensionName ];
    
    internal static DeletionQueue DeletionQueue = new(MaxFramesInFlight);

    internal static void Init()
    {
        Vk = Vk.GetApi();
    }
    
    internal static Instance GetOrCreateInstance(VkSurface surface)
    {
        if (_isInstanceCreated) return Instance;
        
        CreateInstance(surface);
        SetupDebugMessenger();

        _isInstanceCreated = true;
        return Instance;
    }
    
    internal static void CleanUp()
    {
        if (EnableValidationLayers) _debugUtils!.DestroyDebugUtilsMessenger(Instance, _debugMessenger, null);
        Vk.DestroyInstance(Instance, null);
        Vk.Dispose();
    }

    // internal static void BeginRenderingFrame()
    // {
    //     TryAgain:
    //     Vk.WaitForFences(Device.Logical, 1, in _inFlightFences![_currentFrame], true, ulong.MaxValue);
    //
    //     _imageIndex = 0;
    //     var res = _khrSwapChain!.AcquireNextImage(Device.Logical, _swapChain, ulong.MaxValue,
    //         _imageAvailableSemaphores![_currentFrame], default, ref _imageIndex);
    //     if (res is Result.ErrorOutOfDateKhr or Result.SuboptimalKhr) { Resize(); goto TryAgain; }
    //     
    //     if (_imagesInFlight![_imageIndex].Handle != 0)
    //         Vk.WaitForFences(Device.Logical, 1, in _imagesInFlight[_imageIndex], true, ulong.MaxValue);
    //     
    //     _imagesInFlight[_imageIndex] = _inFlightFences[_currentFrame];
    //     Vk.ResetFences(Device.Logical, 1, in _inFlightFences![_currentFrame]);
    //     
    //     CommandBufferBeginInfo beginInfo = new() { SType = StructureType.CommandBufferBeginInfo };
    //     if (Vk.BeginCommandBuffer(_commandBuffers![_currentFrame], in beginInfo) != Result.Success)
    //         throw new Exception("failed to begin recording command buffer!");
    //
    //     var clearValue = stackalloc[]
    //     {
    //         new ClearValue(color: new ClearColorValue { Float32_0 = 28 / 256f, Float32_1 = 150 / 256f, Float32_2 = 197 / 256f, Float32_3 = 1f }),
    //         new ClearValue(depthStencil: new ClearDepthStencilValue(depth: 1f)),
    //     };
    //     RenderPassBeginInfo renderPassInfo = new()
    //     {
    //         SType = StructureType.RenderPassBeginInfo,
    //         RenderPass = DefaultRenderPass,
    //         Framebuffer = CurrentFramebuffer,
    //         RenderArea = {
    //             Offset = { X = 0, Y = 0 },
    //             Extent = ViewportExtent,
    //         },
    //         ClearValueCount = 2,
    //         PClearValues = clearValue,
    //     };
    //     Vk.CmdBeginRenderPass(CurrentCommandBuffer, &renderPassInfo, SubpassContents.Inline);
    //
    //     var vp = new Viewport(0f, 0f, ViewportExtent.Width, ViewportExtent.Height, 0f, 1f);
    //     var sc = new Rect2D(new Offset2D(0, 0), ViewportExtent);
    //
    //     Vk.CmdSetViewport(CurrentCommandBuffer, 0, 1, &vp);
    //     Vk.CmdSetScissor(CurrentCommandBuffer, 0, 1, &sc);
    // }
    // internal static void EndRenderingFrame()
    // {
    //     Vk.CmdEndRenderPass(CurrentCommandBuffer);
    //     if (Vk.EndCommandBuffer(_commandBuffers![_currentFrame]) != Result.Success)
    //         throw new Exception("failed to record command buffer!");
    //
    //     var waitStages = stackalloc[] { PipelineStageFlags.ColorAttachmentOutputBit };
    //     var commandBuffer = stackalloc[] { _commandBuffers![_currentFrame] };
    //     var waitSemaphores = stackalloc[] { _imageAvailableSemaphores![_currentFrame] };
    //     var signalSemaphores = stackalloc[] { _renderFinishedSemaphores![_currentFrame] };
    //     
    //     var submitInfo = new SubmitInfo
    //     {
    //         SType = StructureType.SubmitInfo,
    //         WaitSemaphoreCount = 1,
    //         PWaitSemaphores = waitSemaphores,
    //         PWaitDstStageMask = waitStages,
    //
    //         CommandBufferCount = 1,
    //         PCommandBuffers = commandBuffer,
    //
    //         SignalSemaphoreCount = 1,
    //         PSignalSemaphores = signalSemaphores,
    //     };
    //
    //     var result = Vk.QueueSubmit(_graphicsQueue, 1, in submitInfo, _inFlightFences![_currentFrame]);
    //     if (result is Result.ErrorOutOfDateKhr or Result.SuboptimalKhr) { Resize(); return; }
    //     else if (result != Result.Success) throw new Exception("failed to submit draw command buffer! " + result);
    //
    //     var swapChains = stackalloc[] { _swapChain };
    //     var imageIdx = stackalloc[] { _imageIndex };
    //     
    //     PresentInfoKHR presentInfo = new()
    //     {
    //         SType = StructureType.PresentInfoKhr,
    //
    //         WaitSemaphoreCount = 1,
    //         PWaitSemaphores = signalSemaphores,
    //
    //         SwapchainCount = 1,
    //         PSwapchains = swapChains,
    //
    //         PImageIndices = imageIdx
    //     };
    //     _khrSwapChain!.QueuePresent(_presentQueue, in presentInfo);
    //     _currentFrame = (_currentFrame + 1) % MaxFramesInFlight;
    //     
    //     DeletionQueue.Update();
    // }
    //
    
    // internal static CommandBuffer BeginSingleTimeCommands()
    // {
    //     CommandBufferAllocateInfo allocInfo = new()
    //     {
    //         SType = StructureType.CommandBufferAllocateInfo,
    //         Level = CommandBufferLevel.Primary,
    //         CommandPool = _commandPool,
    //         CommandBufferCount = 1,
    //     };
    //
    //     CommandBuffer cmdBuffer;
    //     Vk.AllocateCommandBuffers(Device.Logical, &allocInfo, &cmdBuffer);
    //
    //     CommandBufferBeginInfo beginInfo = new()
    //     {
    //         SType = StructureType.CommandBufferBeginInfo,
    //         Flags = CommandBufferUsageFlags.OneTimeSubmitBit,
    //     };
    //
    //     Vk.BeginCommandBuffer(cmdBuffer, &beginInfo);
    //     return cmdBuffer;
    // }
    // internal static void EndSingleTimeCommands(CommandBuffer cmdBuffer)
    // {
    //     Vk.EndCommandBuffer(cmdBuffer);
    //
    //     SubmitInfo submitInfo = new()
    //     {
    //         SType = StructureType.SubmitInfo,
    //         CommandBufferCount = 1,
    //         PCommandBuffers = &cmdBuffer
    //     };
    //
    //     Vk.QueueSubmit(_graphicsQueue, 1, &submitInfo, default);
    //     Vk.QueueWaitIdle(_graphicsQueue);
    //
    //     Vk.FreeCommandBuffers(Device.Logical, _commandPool, 1, &cmdBuffer);
    // }
    
    private static void CreateInstance(VkSurface vkSurface)
    {
        if (EnableValidationLayers && !CheckValidationLayerSupport())
            throw new Exception("validation layers requested, but not available!");

        ApplicationInfo appInfo = new()
        {
            SType = StructureType.ApplicationInfo,
            PApplicationName = (byte*)Marshal.StringToHGlobalAnsi("Lattice Program"),
            ApplicationVersion = new Version32(1, 0, 0),
            PEngineName = (byte*)Marshal.StringToHGlobalAnsi("No Engine"),
            EngineVersion = new Version32(1, 0, 0),
            ApiVersion = Vk.Version13
        };

        InstanceCreateInfo createInfo = new()
        {
            SType = StructureType.InstanceCreateInfo,
            PApplicationInfo = &appInfo
        };

        var extensions = GetRequiredExtensions(vkSurface);
        createInfo.EnabledExtensionCount = (uint)extensions.Length;
        createInfo.PpEnabledExtensionNames = (byte**)SilkMarshal.StringArrayToPtr(extensions); ;

        if (EnableValidationLayers)
        {
            createInfo.EnabledLayerCount = (uint)ValidationLayers.Length;
            createInfo.PpEnabledLayerNames = (byte**)SilkMarshal.StringArrayToPtr(ValidationLayers);

            DebugUtilsMessengerCreateInfoEXT debugCreateInfo = new();
            PopulateDebugMessengerCreateInfo(ref debugCreateInfo);
            createInfo.PNext = &debugCreateInfo;
        }
        else
        {
            createInfo.EnabledLayerCount = 0;
            createInfo.PNext = null;
        }

        if (Vk.CreateInstance(in createInfo, null, out Instance) != Result.Success)
            throw new Exception("failed to create instance!");

        Marshal.FreeHGlobal((IntPtr)appInfo.PApplicationName);
        Marshal.FreeHGlobal((IntPtr)appInfo.PEngineName);
        SilkMarshal.Free((nint)createInfo.PpEnabledExtensionNames);

        if (EnableValidationLayers) SilkMarshal.Free((nint)createInfo.PpEnabledLayerNames);
    }

    internal static bool TryGetInstanceExtension<T>(out T extension) where T : NativeExtension<Vk>
        => Vk.TryGetInstanceExtension(Instance, out extension);
    internal static bool TryGetDeviceExtension<T>(VkDevice device, out T extension) where T : NativeExtension<Vk>
        => Vk.TryGetDeviceExtension(Instance, device.Logical, out extension);
    
    private static void PopulateDebugMessengerCreateInfo(ref DebugUtilsMessengerCreateInfoEXT createInfo)
    {
        createInfo.SType = StructureType.DebugUtilsMessengerCreateInfoExt;
        createInfo.MessageSeverity = DebugUtilsMessageSeverityFlagsEXT.VerboseBitExt |
                                     DebugUtilsMessageSeverityFlagsEXT.WarningBitExt |
                                     DebugUtilsMessageSeverityFlagsEXT.ErrorBitExt;
        createInfo.MessageType = DebugUtilsMessageTypeFlagsEXT.GeneralBitExt |
                                 DebugUtilsMessageTypeFlagsEXT.PerformanceBitExt |
                                 DebugUtilsMessageTypeFlagsEXT.ValidationBitExt;
        createInfo.PfnUserCallback = (DebugUtilsMessengerCallbackFunctionEXT)DebugCallback;
    }

    private static void SetupDebugMessenger()
    {
        if (!EnableValidationLayers) return;
        
        if (!Vk!.TryGetInstanceExtension(Instance, out _debugUtils)) return;

        DebugUtilsMessengerCreateInfoEXT createInfo = new();
        PopulateDebugMessengerCreateInfo(ref createInfo);

        if (_debugUtils!.CreateDebugUtilsMessenger(Instance, in createInfo, null, out _debugMessenger) != Result.Success)
            throw new Exception("failed to set up debug messenger!");
    }

    
    private static PhysicalDevice PickPhysicalDevice(VkSurface surface)
    {
        PhysicalDevice physicalDevice = default;
        var devices = Vk!.GetPhysicalDevices(Instance);

        foreach (var dev in devices)
        {
            if (!IsPhysicalDeviceSuitable(dev, surface)) continue;
            physicalDevice = dev;

            Vk.GetPhysicalDeviceProperties(physicalDevice, out var properties);
            Console.WriteLine($"Device name: {SilkMarshal.PtrToString((nint)properties.DeviceName)}");
            Console.WriteLine($"API version: {properties.ApiVersion}");
            break;
        }

        if (physicalDevice.Handle == 0) throw new Exception("failed to find a suitable GPU!");
        return physicalDevice;
    }

    internal static VkDevice CreateDevice(VkSurface surface)
    {
        PhysicalDevice physicalDevice = PickPhysicalDevice(surface);
        Device logicalDevice = default;
        
        var indices = FindQueueFamilies(physicalDevice, surface);

        var uniqueQueueFamilies = new[] { indices.GraphicsFamily!.Value, indices.PresentFamily!.Value };
        uniqueQueueFamilies = uniqueQueueFamilies.Distinct().ToArray();

        using var mem = GlobalMemory.Allocate(uniqueQueueFamilies.Length * sizeof(DeviceQueueCreateInfo));
        var queueCreateInfos = (DeviceQueueCreateInfo*)Unsafe.AsPointer(ref mem.GetPinnableReference());

        var queuePriority = 1.0f;
        for (var i = 0; i < uniqueQueueFamilies.Length; i++)
        {
            queueCreateInfos[i] = new DeviceQueueCreateInfo
            {
                SType = StructureType.DeviceQueueCreateInfo,
                QueueFamilyIndex = uniqueQueueFamilies[i],
                QueueCount = 1,
                PQueuePriorities = &queuePriority
            };
        }

        PhysicalDeviceFeatures deviceFeatures = new();

        DeviceCreateInfo createInfo = new()
        {
            SType = StructureType.DeviceCreateInfo,
            QueueCreateInfoCount = (uint)uniqueQueueFamilies.Length,
            PQueueCreateInfos = queueCreateInfos,

            PEnabledFeatures = &deviceFeatures,

            EnabledExtensionCount = (uint)DeviceExtensions.Length,
            PpEnabledExtensionNames = (byte**)SilkMarshal.StringArrayToPtr(DeviceExtensions)
        };

        if (EnableValidationLayers)
        {
            createInfo.EnabledLayerCount = (uint)ValidationLayers.Length;
            createInfo.PpEnabledLayerNames = (byte**)SilkMarshal.StringArrayToPtr(ValidationLayers);
        }
        else createInfo.EnabledLayerCount = 0;
        
        if (Vk!.CreateDevice(physicalDevice, in createInfo, null, out logicalDevice) != Result.Success)
            throw new Exception("failed to create logical device!");
        
        Vk!.GetDeviceQueue(logicalDevice, indices.GraphicsFamily!.Value, 0, out var graphicsQueue);
        Vk!.GetDeviceQueue(logicalDevice, indices.PresentFamily!.Value, 0, out var presentQueue);

        if (EnableValidationLayers) SilkMarshal.Free((nint)createInfo.PpEnabledLayerNames);
        SilkMarshal.Free((nint)createInfo.PpEnabledExtensionNames);

        return new VkDevice(
            logicalDevice,
            physicalDevice,
            graphicsQueue,
            presentQueue
        );
    }
    
    private static bool IsPhysicalDeviceSuitable(PhysicalDevice device, VkSurface surface)
    {
        var indices = FindQueueFamilies(device, surface);

        bool extensionsSupported = CheckDeviceExtensionsSupport(device);

        bool swapChainAdequate = false;
        if (extensionsSupported)
        {
            var swapChainSupport = QuerySwapChainSupport(device, surface);
            swapChainAdequate = swapChainSupport.Formats.Length != 0 && swapChainSupport.PresentModes.Length != 0;
        }

        return indices.IsComplete() && extensionsSupported && swapChainAdequate;
    }

    private static bool CheckDeviceExtensionsSupport(PhysicalDevice device)
    {
        uint extentionsCount = 0;
        Vk!.EnumerateDeviceExtensionProperties(device, (byte*)null, ref extentionsCount, null);

        var availableExtensions = new ExtensionProperties[extentionsCount];
        fixed (ExtensionProperties* availableExtensionsPtr = availableExtensions)
        {
            Vk!.EnumerateDeviceExtensionProperties(device, (byte*)null, ref extentionsCount, availableExtensionsPtr);
        }

        var availableExtensionNames = availableExtensions.Select(extension => Marshal.PtrToStringAnsi((IntPtr)extension.ExtensionName)).ToHashSet();

        return DeviceExtensions.All(availableExtensionNames.Contains);

    }
    
    private static string[] GetRequiredExtensions(VkSurface surface)
    {
        HashSet<string> extList = [];

        var extensions = surface.GetExtensions();
        foreach (var i in extensions) extList.Add(i);

        extList.Add("VK_KHR_surface");
        
        // extList.Add(Environment.GetEnvironmentVariable("XDG_SESSION_TYPE") == "wayland" && !RunningUnderRenderDoc()
        //     ? "VK_KHR_wayland_surface"
        //     : "VK_KHR_xlib_surface");
        
        if (EnableValidationLayers) extList.Add(ExtDebugUtils.ExtensionName);
        
        Console.WriteLine($"VK Extensions:\t{string.Join("\t", extList)}");
        return extList.ToArray();
    }

    private static bool CheckValidationLayerSupport()
    {
        uint layerCount = 0;
        Vk!.EnumerateInstanceLayerProperties(ref layerCount, null);
        var availableLayers = new LayerProperties[layerCount];
        fixed (LayerProperties* availableLayersPtr = availableLayers)
        {
            Vk!.EnumerateInstanceLayerProperties(ref layerCount, availableLayersPtr);
        }

        var availableLayerNames = availableLayers.Select(layer => Marshal.PtrToStringAnsi((IntPtr)layer.LayerName)).ToHashSet();

        return ValidationLayers.All(availableLayerNames.Contains);
    }
    
    private static uint DebugCallback(
        DebugUtilsMessageSeverityFlagsEXT messageSeverity,
        DebugUtilsMessageTypeFlagsEXT messageTypes,
        DebugUtilsMessengerCallbackDataEXT* pCallbackData,
        void* pUserData
    )
    {
        Console.WriteLine($"# vk validation layer: " + Marshal.PtrToStringAnsi((nint)pCallbackData->PMessage));
        return Vk.False;
    }
    
    private static bool RunningUnderRenderDoc()
    {
        return Environment.GetEnvironmentVariable("RENDERDOC_CAPOPTS") != null
               || Environment.GetEnvironmentVariable("RENDERDOC_CAPFILE") != null;
    }

    
    

}
