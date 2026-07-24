using Silk.NET.Vulkan;
using Semaphore = Silk.NET.Vulkan.Semaphore;

namespace Lattice.RenderServer_VkImpl;

internal static unsafe partial class Vulkan
{
    
    // private static void CreateCommandPool()
    // {
    //     var queueFamilyIndices = FindQueueFamilies(Device.Physical);
    //
    //     CommandPoolCreateInfo poolInfo = new()
    //     {
    //         SType = StructureType.CommandPoolCreateInfo,
    //         QueueFamilyIndex = queueFamilyIndices.GraphicsFamily!.Value,
    //         Flags = CommandPoolCreateFlags.ResetCommandBufferBit
    //     };
    //
    //     if (Vk!.CreateCommandPool(Device.Logical, in poolInfo, null, out _commandPool) != Result.Success)
    //         throw new Exception("Failed to create command pool");
    // }
    //
    // private static void CreateCommandBuffers()
    // {
    //     _commandBuffers = new CommandBuffer[MaxFramesInFlight];
    //
    //     CommandBufferAllocateInfo allocInfo = new()
    //     {
    //         SType = StructureType.CommandBufferAllocateInfo,
    //         CommandPool = _commandPool,
    //         Level = CommandBufferLevel.Primary,
    //         CommandBufferCount = (uint)_commandBuffers.Length,
    //     };
    //
    //     fixed (CommandBuffer* commandBuffersPtr = _commandBuffers)
    //     {
    //         if (Vk!.AllocateCommandBuffers(Device.Logical, in allocInfo, commandBuffersPtr) != Result.Success)
    //             throw new Exception("failed to allocate command buffers!");
    //     }
    // }
    //
    // private static void CreateSyncObjects()
    // {
    //     _imageAvailableSemaphores = new Semaphore[MaxFramesInFlight];
    //     _renderFinishedSemaphores = new Semaphore[MaxFramesInFlight];
    //     _inFlightFences = new Fence[MaxFramesInFlight];
    //     _imagesInFlight = new Fence[_swapChainImages!.Length];
    //
    //     SemaphoreCreateInfo semaphoreInfo = new()
    //     {
    //         SType = StructureType.SemaphoreCreateInfo,
    //     };
    //
    //     FenceCreateInfo fenceInfo = new()
    //     {
    //         SType = StructureType.FenceCreateInfo,
    //         Flags = FenceCreateFlags.SignaledBit,
    //     };
    //
    //     for (var i = 0; i < MaxFramesInFlight; i++)
    //     {
    //         if (Vk.CreateSemaphore(Device.Logical, in semaphoreInfo, null, out _imageAvailableSemaphores[i]) != Result.Success ||
    //             Vk.CreateFence(Device.Logical, in fenceInfo, null, out _inFlightFences[i]) != Result.Success)
    //         {
    //             throw new Exception("failed to create synchronization objects for a frame!");
    //         }
    //     }
    //     
    //     for (var i = 0; i < MaxFramesInFlight; i++)
    //     {
    //         var res = Vk.CreateSemaphore(Device.Logical, in semaphoreInfo, null, out _renderFinishedSemaphores[i]);
    //         if (res != Result.Success ) throw new Exception("failed to create synchronization objects for a frame!");
    //     }
    // }
    //
    
}
