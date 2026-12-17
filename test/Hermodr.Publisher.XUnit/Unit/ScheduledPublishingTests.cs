// Copyright (c) Antonello Provenzano and other contributors. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for details.

using CloudNative.CloudEvents;

using Microsoft.Extensions.DependencyInjection;

namespace Hermodr;

[Trait("Category", "Unit")]
[Trait("Feature", "Scheduling")]
public static class ScheduledPublishingTests
{
    private static readonly DateTimeOffset FixedNow = DateTimeOffset.UtcNow;

    // A publisher that waits for the scheduled time will hit the test timeout.
    [Fact(Timeout = 10_000)]
    public static async Task Should_PublishWithoutWaiting_When_ChannelDoesNotSupportScheduling()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddEventPublisher().UseSystemTime<FixedSystemTime>().AddChannel<NonSchedulingTestChannel>();

        using var provider = services.BuildServiceProvider();
        var publisher = provider.GetRequiredService<EventPublisher>();
        var channel = provider.GetRequiredService<NonSchedulingTestChannel>();

        var @event = new CloudEvent
        {
            Type = "test.event",
            Source = new Uri("https://example.com"),
            Id = Guid.NewGuid().ToString("N"),
        };

        var options = new TestPublishOptions
        {
            ScheduleDeliveryAt = FixedNow.AddHours(1),
        };

        // Act
        await publisher.PublishEventAsync(@event, options, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(1, channel.PublishCount);
    }

    [Fact(Timeout = 10_000)]
    public static async Task Should_ForwardScheduleWithoutWaiting_When_ChannelSupportsScheduling()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddEventPublisher().UseSystemTime<FixedSystemTime>().AddChannel<NativeSchedulingTestChannel>();

        using var provider = services.BuildServiceProvider();
        var publisher = provider.GetRequiredService<EventPublisher>();
        var channel = provider.GetRequiredService<NativeSchedulingTestChannel>();

        var @event = new CloudEvent
        {
            Type = "test.event",
            Source = new Uri("https://example.com"),
            Id = Guid.NewGuid().ToString("N"),
        };

        var scheduledAt = FixedNow.AddHours(1);
        var options = new TestPublishOptions
        {
            ScheduleDeliveryAt = scheduledAt,
        };

        // Act
        await publisher.PublishEventAsync(@event, options, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(1, channel.PublishCount);
        Assert.Equal(scheduledAt, channel.LastScheduleDeliveryAt);
    }

    private sealed class TestPublishOptions : EventPublishOptions
    {
    }

    private sealed class NonSchedulingTestChannel : EventPublishChannel<TestPublishOptions>
    {
        public NonSchedulingTestChannel(IServiceProvider? serviceProvider = null)
            : base(new TestPublishOptions(), serviceProvider ?? new ServiceCollection().BuildServiceProvider())
        {
        }

        public int PublishCount { get; private set; }

        protected override Task PublishCoreAsync(CloudEvent @event, TestPublishOptions options, CancellationToken cancellationToken)
        {
            PublishCount++;
            return Task.CompletedTask;
        }
    }

    private sealed class NativeSchedulingTestChannel : EventPublishChannel<TestPublishOptions>, IScheduledEventPublishChannel
    {
        public NativeSchedulingTestChannel(IServiceProvider? serviceProvider = null)
            : base(new TestPublishOptions(), serviceProvider ?? new ServiceCollection().BuildServiceProvider())
        {
        }

        public int PublishCount { get; private set; }

        public DateTimeOffset? LastScheduleDeliveryAt { get; private set; }

        protected override Task PublishCoreAsync(CloudEvent @event, TestPublishOptions options, CancellationToken cancellationToken)
        {
            PublishCount++;
            LastScheduleDeliveryAt = options.ScheduleDeliveryAt;
            return Task.CompletedTask;
        }
    }

    private sealed class FixedSystemTime : IEventSystemTime
    {
        public DateTimeOffset UtcNow => FixedNow;
    }
}
