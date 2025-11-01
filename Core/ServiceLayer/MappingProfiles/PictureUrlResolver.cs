using AutoMapper;
using AutoMapper.Execution;
using DomainLayer.Models;
using Microsoft.Extensions.Configuration;
using Shared.DTOs;

namespace ServiceLayer.MappingProfiles;

public class PictureUrlResolver (IConfiguration _configration) : IValueResolver<Product, ProductDto, string>
{
    public string Resolve(Product source, ProductDto destination, string destMember, ResolutionContext context)
    {
        if (string.IsNullOrWhiteSpace(source.PictureUrl))
        {
            return string.Empty;
        }
        var url = _configration.GetSection("Urls")["BaseUrl"];
        return $"{url}{source.PictureUrl}";
    }
}