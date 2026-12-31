using Microsoft.Extensions.Localization;

namespace RaizesDoNordeste.Api.Localization;

public sealed class MessageResolver : IMessageResolver
{
    private readonly IStringLocalizer<Messages> _localizer;

    public MessageResolver(IStringLocalizer<Messages> localizer)
    {
        _localizer = localizer;
    }

    public string Resolve(string code)
    {
        return _localizer[code].Value;
    }
}