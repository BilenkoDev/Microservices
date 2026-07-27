using AutoMapper;
using Contracts;
using SearchService.Models;
// using AuctionService.DTOs;
// using AuctionService.Entities;

namespace SearchService;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<AuctionCreated, Item>();
        CreateMap<AuctionUpdated, Item>();
    }

}