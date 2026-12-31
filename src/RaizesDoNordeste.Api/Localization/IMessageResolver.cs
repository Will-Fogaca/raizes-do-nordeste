namespace RaizesDoNordeste.Api.Localization;

public interface IMessageResolver
{
    string Resolve(string code);
}