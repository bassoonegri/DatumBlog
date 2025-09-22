using DatumBlog.Application.Dtos;
using DatumBlog.Application.Services;
using DatumBlog.Tests.Fakes;
using FluentAssertions;

namespace DatumBlog.Tests.Services;

public class PostServiceTests
{
    [Fact]
    public async Task Create_Should_Broadcast_And_Return_Dto()
    {
        var repo = new InMemoryPostRepository();
        var bus = new TestNotificationBus();
        var svc = new PostService(repo, bus);

        var r = await svc.CreateAsync(new CreatePostRequest("Titulo", "conteudo"), authorId: 1);

        r.IsSuccess.Should().BeTrue();
        r.Value!.Title.Should().Be("Titulo");
        bus.Sent.Should().HaveCount(1);
        bus.Sent[0].Should().Contain("\"type\":\"new_post\"");
    }

    [Theory]
    [InlineData("", "ok")]
    [InlineData("ok", "")]
    [InlineData(" ", " ")]
    public async Task Create_Invalid_Data_Should_Fail(string title, string content)
    {
        var repo = new InMemoryPostRepository();
        var bus = new TestNotificationBus();
        var svc = new PostService(repo, bus);

        var r = await svc.CreateAsync(new CreatePostRequest(title, content), authorId: 1);
        r.IsSuccess.Should().BeFalse();
        r.ErrorMessage.Should().Be("Title and Content are required");
        bus.Sent.Should().BeEmpty();
    }

    [Fact]
    public async Task Update_NotFound_Should_Fail()
    {
        var repo = new InMemoryPostRepository();
        var svc = new PostService(repo, new TestNotificationBus());

        var r = await svc.UpdateAsync(999, new UpdatePostRequest("x", "y"), requesterId: 1);
        r.IsSuccess.Should().BeFalse();
        r.ErrorMessage.Should().Be(PostService.ErrorNotFound);
    }

    [Fact]
    public async Task Update_NotOwner_Should_Fail()
    {
        var repo = new InMemoryPostRepository();
        var svc = new PostService(repo, new TestNotificationBus());
        var created = await svc.CreateAsync(new CreatePostRequest("t", "c"), authorId: 1);

        var r = await svc.UpdateAsync(created.Value!.Id, new UpdatePostRequest("novo", "novo"), requesterId: 2);
        r.IsSuccess.Should().BeFalse();
        r.ErrorMessage.Should().Be(PostService.ErrorNotOwner);
    }

    [Fact]
    public async Task Update_Ok_Should_Modify()
    {
        var repo = new InMemoryPostRepository();
        var svc = new PostService(repo, new TestNotificationBus());
        var created = await svc.CreateAsync(new CreatePostRequest("t", "c"), authorId: 1);

        var r = await svc.UpdateAsync(created.Value!.Id, new UpdatePostRequest("ajustado", "texto"), requesterId: 1);
        r.IsSuccess.Should().BeTrue();
        r.Value!.Title.Should().Be("ajustado");
        r.Value.Content.Should().Be("texto");
    }

    [Fact]
    public async Task Delete_NotOwner_Should_Fail()
    {
        var repo = new InMemoryPostRepository();
        var svc = new PostService(repo, new TestNotificationBus());
        var created = await svc.CreateAsync(new CreatePostRequest("t", "c"), authorId: 1);

        var r = await svc.DeleteAsync(created.Value!.Id, requesterId: 2);
        r.IsSuccess.Should().BeFalse();
        r.ErrorMessage.Should().Be(PostService.ErrorNotOwner);
    }

    [Fact]
    public async Task Delete_Ok_Should_Succeed()
    {
        var repo = new InMemoryPostRepository();
        var svc = new PostService(repo, new TestNotificationBus());
        var created = await svc.CreateAsync(new CreatePostRequest("t", "c"), authorId: 1);

        var r = await svc.DeleteAsync(created.Value!.Id, requesterId: 1);
        r.IsSuccess.Should().BeTrue();
        r.Value.Should().BeTrue();
    }
}
