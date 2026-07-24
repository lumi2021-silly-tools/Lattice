using Lattice.Core;
using Silk.NET.Core.Contexts;
using Silk.NET.Core.Native;
using Silk.NET.Vulkan;
using Silk.NET.Vulkan.Extensions.KHR;

namespace Lattice.RenderServer_VkImpl.Resources;

internal unsafe class VkSurface : IDisposable, IRenderServer.IWindowSurface
{
    public readonly VkDevice Device;
    private readonly Instance _instance;
    
    public SurfaceKHR Handle;
    public KhrSurface KhrSurface;

    public KhrSwapchain KhrSwapChain = null!;
    public SwapchainKHR SwapChain;

    public Image[]? SwapChainImages;
    public ImageView[]? SwapChainImageViews;
    public VkFramebuffer[]? Framebuffers;

    public RenderPass DefaultRenderPass;
    public Extent2D ViewportExtent;
    public Format ImageFormat;

    private VkSwapChainSupportDetails _swapChainSupportDetails;
    
    private Image _depthImage;
    private DeviceMemory _depthImageMemory;
    private ImageView _depthImageView;

    private SurfaceFormatKHR _surfaceFormat;
    private PresentModeKHR _presentMode;
    private uint _swapChainImageCount;
    private bool _disposed;

    private IVkSurface _vkSurface;

    public VkSurface(IVkSurface vkSurface)
    {
        _vkSurface = vkSurface;
        _instance  = Vulkan.GetOrCreateInstance(this);
        
        if (!Vulkan.TryGetInstanceExtension<KhrSurface>(out var khrSurface))
            throw new NotSupportedException("KHR_surface extension not found!");
        
        KhrSurface = khrSurface;
        Handle     = _vkSurface.Create<AllocationCallbacks>(_instance.ToHandle(), null).ToSurface();
        Device     = Vulkan.CreateDevice(this);
        
        CreateSwapChain();

        Device = Vulkan.CreateDevice(this);
        
        CreateImageViews();
        CreateRenderPass();
        CreateDepthResources();
        CreateFramebuffers();
    }
    
    public void ResizeSurface(uint newWidth, uint newHeight)
    {
        Device.WaitIdle();

        CleanupSwapChain();
        
        CreateSwapChain(newWidth, newHeight);
        CreateImageViews();
        CreateDepthResources();
        CreateFramebuffers();
    }

    public string[] GetExtensions()
    {
        var stringsPtr = _vkSurface.GetRequiredExtensions(out var count);
        return SilkMarshal.PtrToStringArray((nint)stringsPtr, (int)count);
    }
    
    private void CreateSwapChain(uint width = 0, uint height = 0)
    {
        _swapChainSupportDetails = QuerySwapChainSupport(Device);
        
        _surfaceFormat = ChooseSwapSurfaceFormat(_swapChainSupportDetails.Formats);
        _presentMode   = ChoosePresentMode(_swapChainSupportDetails.PresentModes);
        ViewportExtent = ChooseSwapExtent(_swapChainSupportDetails.Capabilities, width, height);
        ImageFormat    = _surfaceFormat.Format;

        _swapChainImageCount = _swapChainSupportDetails.Capabilities.MinImageCount + 1;
        if (_swapChainSupportDetails.Capabilities.MaxImageCount > 0 &&
            _swapChainImageCount > _swapChainSupportDetails.Capabilities.MaxImageCount)
        {
            _swapChainImageCount = _swapChainSupportDetails.Capabilities.MaxImageCount;
        }

        ResetSwapChain();
    }
    
    private void ResetSwapChain()
    {
        var oldSwapChain = SwapChain;
        
        SwapchainCreateInfoKHR creatInfo = new()
        {
            SType = StructureType.SwapchainCreateInfoKhr,
            Surface = Handle,

            MinImageCount = _swapChainImageCount,
            ImageFormat = _surfaceFormat.Format,
            ImageColorSpace = _surfaceFormat.ColorSpace,
            ImageExtent = ViewportExtent,
            ImageArrayLayers = 1,
            ImageUsage = ImageUsageFlags.ColorAttachmentBit,
            PresentMode = PresentModeKHR.FifoKhr,
        };

        var indices = Vulkan.FindQueueFamilies(Device, this);
        var queueFamilyIndices = stackalloc[] { indices.GraphicsFamily!.Value, indices.PresentFamily!.Value };

        if (indices.GraphicsFamily != indices.PresentFamily)
        {
            creatInfo = creatInfo with
            {
                ImageSharingMode = SharingMode.Concurrent,
                QueueFamilyIndexCount = 2,
                PQueueFamilyIndices = queueFamilyIndices,
            };
        }
        else creatInfo.ImageSharingMode = SharingMode.Exclusive;

        creatInfo = creatInfo with
        {
            PreTransform = _swapChainSupportDetails.Capabilities.CurrentTransform,
            CompositeAlpha = CompositeAlphaFlagsKHR.OpaqueBitKhr,
            PresentMode = _presentMode,
            Clipped = true,

            OldSwapchain = oldSwapChain
        };

        if (!Vulkan.TryGetDeviceExtension(Device, out KhrSwapChain))
            throw new NotSupportedException("VK_KHR_swapchain extension not found.");

        var res = KhrSwapChain.CreateSwapchain(Device.Logical, in creatInfo, null, out SwapChain);
        if (res != Result.Success) throw new Exception("Failed to create swap chain!");
        if (oldSwapChain.Handle != 0) KhrSwapChain.DestroySwapchain(Device.Logical, oldSwapChain, null);
        
        KhrSwapChain.GetSwapchainImages(Device.Logical, SwapChain, ref _swapChainImageCount, null);
        SwapChainImages = new Image[_swapChainImageCount];
        fixed (Image* swapChainImagesPtr = SwapChainImages)
            KhrSwapChain.GetSwapchainImages(Device.Logical, SwapChain, ref _swapChainImageCount, swapChainImagesPtr);
    }

    private void CreateImageViews()
    {
        SwapChainImageViews = new ImageView[SwapChainImages!.Length];

        for (var i = 0; i < SwapChainImages.Length; i++)
        {
            ImageViewCreateInfo createInfo = new()
            {
                SType = StructureType.ImageViewCreateInfo,
                Image = SwapChainImages[i],
                ViewType = ImageViewType.Type2D,
                Format = _surfaceFormat.Format,
                Components =
                {
                    R = ComponentSwizzle.Identity,
                    G = ComponentSwizzle.Identity,
                    B = ComponentSwizzle.Identity,
                    A = ComponentSwizzle.Identity,
                },
                SubresourceRange =
                {
                    AspectMask = ImageAspectFlags.ColorBit,
                    BaseMipLevel = 0,
                    LevelCount = 1,
                    BaseArrayLayer = 0,
                    LayerCount = 1,
                }
            };

            if (Vulkan.Vk.CreateImageView(Device.Logical, in createInfo, null, out SwapChainImageViews[i]) != Result.Success)
                throw new Exception("Falha ao criar ImageViews do Swapchain!");
        }
    }

    private void CreateRenderPass()
    {
        AttachmentDescription colorAttachment = new()
        {
            Format = _surfaceFormat.Format,
            Samples = SampleCountFlags.Count1Bit,
            LoadOp = AttachmentLoadOp.Clear,
            StoreOp = AttachmentStoreOp.Store,
            StencilLoadOp = AttachmentLoadOp.DontCare,
            InitialLayout = ImageLayout.Undefined,
            FinalLayout = ImageLayout.PresentSrcKhr,
        };

        AttachmentDescription depthAttachment = new()
        {
            Format = Format.D32Sfloat,
            Samples = SampleCountFlags.Count1Bit,
            LoadOp = AttachmentLoadOp.Clear,
            StoreOp = AttachmentStoreOp.DontCare,
            StencilLoadOp = AttachmentLoadOp.DontCare,
            StencilStoreOp = AttachmentStoreOp.DontCare,
            InitialLayout = ImageLayout.Undefined,
            FinalLayout = ImageLayout.DepthStencilAttachmentOptimal
        };

        AttachmentReference colorAttachmentRef = new()
        {
            Attachment = 0,
            Layout = ImageLayout.ColorAttachmentOptimal,
        };

        AttachmentReference depthAttachmentRef = new()
        {
            Attachment = 1,
            Layout = ImageLayout.DepthStencilAttachmentOptimal
        };

        SubpassDescription subpass = new()
        {
            PipelineBindPoint = PipelineBindPoint.Graphics,
            ColorAttachmentCount = 1,
            PColorAttachments = &colorAttachmentRef,
            PDepthStencilAttachment = &depthAttachmentRef,
        };

        SubpassDependency dependency = new()
        {
            SrcSubpass = Vk.SubpassExternal,
            DstSubpass = 0,
            SrcStageMask = PipelineStageFlags.ColorAttachmentOutputBit | PipelineStageFlags.EarlyFragmentTestsBit,
            SrcAccessMask = 0,
            DstStageMask = PipelineStageFlags.ColorAttachmentOutputBit | PipelineStageFlags.EarlyFragmentTestsBit,
            DstAccessMask = AccessFlags.ColorAttachmentWriteBit | AccessFlags.DepthStencilAttachmentWriteBit
        };

        var attachments = stackalloc[] { colorAttachment, depthAttachment };
        RenderPassCreateInfo renderPassInfo = new()
        {
            SType = StructureType.RenderPassCreateInfo,
            AttachmentCount = 2,
            PAttachments = attachments,
            SubpassCount = 1,
            PSubpasses = &subpass,
            DependencyCount = 1,
            PDependencies = &dependency,
        };

        if (Vulkan.Vk.CreateRenderPass(Device.Logical, in renderPassInfo, null, out var renderPass) != Result.Success)
            throw new Exception("Failed to create RenderPass");

        DefaultRenderPass = renderPass;
    }

    private void CreateDepthResources()
    {
        const Format depthFormat = Format.D32Sfloat;

        Vulkan.CreateImage(
            Device,
            ViewportExtent.Width,
            ViewportExtent.Height,
            depthFormat,
            ImageTiling.Optimal,
            ImageUsageFlags.DepthStencilAttachmentBit,
            MemoryPropertyFlags.DeviceLocalBit,
            out _depthImage,
            out _depthImageMemory,
            out _
        );

        _depthImageView = Vulkan.CreateImageView(Device, _depthImage, depthFormat, ImageAspectFlags.DepthBit);
    }

    private void CreateFramebuffers()
    {
        Framebuffers = new VkFramebuffer[SwapChainImageViews!.Length];

        for (var i = 0; i < SwapChainImageViews.Length; i++)
        {
            Span<ImageView> attachments =
            [
                SwapChainImageViews[i],
                _depthImageView
            ];
            Framebuffers[i] = new VkFramebuffer(Device, DefaultRenderPass, attachments, ViewportExtent);
        }
    }

    private void CleanupSwapChain()
    {
        if (_depthImageView.Handle != 0) Vulkan.Vk.DestroyImageView(Device.Logical, _depthImageView, null);
        if (_depthImage.Handle != 0) Vulkan.Vk.DestroyImage(Device.Logical, _depthImage, null);
        if (_depthImageMemory.Handle != 0) Vulkan.Vk.FreeMemory(Device.Logical, _depthImageMemory, null);
        
        if (Framebuffers != null)
        {
            foreach (var framebuffer in Framebuffers) Vulkan.DestroyFramebuffer(Device, framebuffer.Handle);
            Framebuffers = null;
        }
        
        if (SwapChainImageViews != null)
        {
            foreach (var imageView in SwapChainImageViews)
                Vulkan.Vk.DestroyImageView(Device.Logical, imageView, null);
            SwapChainImageViews = null;
        }
    }

    #region Helper Selection Methods

    private VkSwapChainSupportDetails QuerySwapChainSupport(VkDevice device)
    { 
        VkSwapChainSupportDetails details;
        KhrSurface.GetPhysicalDeviceSurfaceCapabilities(device.Physical, Handle, out details.Capabilities);

        uint formatCount = 0;
        KhrSurface.GetPhysicalDeviceSurfaceFormats(device.Physical, Handle, ref formatCount, null);
        if (formatCount != 0)
        {
            details.Formats = new SurfaceFormatKHR[formatCount];
            fixed (SurfaceFormatKHR* formatsPtr = details.Formats)
                KhrSurface.GetPhysicalDeviceSurfaceFormats(device.Physical, Handle, ref formatCount, formatsPtr);
        }
        else details.Formats = Array.Empty<SurfaceFormatKHR>();

        uint presentModeCount = 0;
        KhrSurface.GetPhysicalDeviceSurfacePresentModes(device.Physical, Handle, ref presentModeCount, null);
        if (presentModeCount != 0)
        {
            details.PresentModes = new PresentModeKHR[presentModeCount];
            fixed (PresentModeKHR* presentModesPtr = details.PresentModes)
                KhrSurface.GetPhysicalDeviceSurfacePresentModes(device.Physical, Handle, ref presentModeCount, presentModesPtr);
        }
        else details.PresentModes = [];

        return details;
    }
    private static SurfaceFormatKHR ChooseSwapSurfaceFormat(IReadOnlyList<SurfaceFormatKHR> availableFormats)
    {
        foreach (var availableFormat in availableFormats)
        {
            if (availableFormat is { Format: Format.B8G8R8A8Srgb, ColorSpace: ColorSpaceKHR.SpaceSrgbNonlinearKhr })
                return availableFormat;
        }
        return availableFormats[0];
    }
    private static PresentModeKHR ChoosePresentMode(IReadOnlyList<PresentModeKHR> availablePresentModes)
    {
        foreach (var availablePresentMode in availablePresentModes)
        {
            if (availablePresentMode == PresentModeKHR.MailboxKhr)
                return availablePresentMode;
        }
        return PresentModeKHR.FifoKhr;
    }
    private static Extent2D ChooseSwapExtent(SurfaceCapabilitiesKHR capabilities, uint width, uint height)
    {
        if (capabilities.CurrentExtent.Width != uint.MaxValue) 
            return capabilities.CurrentExtent;

        Extent2D actualExtent = new()
        {
            Width = width,
            Height = height,
        };

        actualExtent.Width = Math.Clamp(actualExtent.Width, capabilities.MinImageExtent.Width, capabilities.MaxImageExtent.Width);
        actualExtent.Height = Math.Clamp(actualExtent.Height, capabilities.MinImageExtent.Height, capabilities.MaxImageExtent.Height);

        return actualExtent;
    }

    #endregion

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    ~VkSurface() => Dispose(false);

    private void Dispose(bool disposing)
    {
        if (_disposed) return;

        CleanupSwapChain();

        if (DefaultRenderPass.Handle != 0)
            Vulkan.Vk.DestroyRenderPass(Device.Logical, DefaultRenderPass, null);

        if (SwapChain.Handle != 0 && KhrSwapChain != null!)
            KhrSwapChain.DestroySwapchain(Device.Logical, SwapChain, null);

        if (Handle.Handle != 0)
        {
            var surfaceToDestroy = Handle;
            var instance = _instance;
            var khrSurface = KhrSurface;

            Vulkan.DeletionQueue.Push(() => khrSurface.DestroySurface(instance, surfaceToDestroy, null));
        }

        _disposed = true;
    }
}