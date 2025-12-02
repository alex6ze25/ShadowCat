using AutoMapper;
using ShadowCat.Core.Entities;
using ShadowCat.Core.DTOs.Requests;
using ShadowCat.Core.DTOs.Responses;
using System;

namespace ShadowCat.Core.Mappings
{
    public class UserMapping : Profile
    {
        public UserMapping()
        {
            // User -> UserResponseDto
            CreateMap<User, UserResponseDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id)) // ✅ Guid vers Guid
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.Username))
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName ?? string.Empty))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName ?? string.Empty))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.LastLoginAt, opt => opt.MapFrom(src => src.LastSeen))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => (DateTime?)null))
                .ForMember(dest => dest.EmailVerified, opt => opt.MapFrom(src => false))
                .ForMember(dest => dest.TwoFactorEnabled, opt => opt.MapFrom(src => false));

            // RegisterRequestDto -> User
            CreateMap<RegisterRequestDto, User>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid()))
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.Username))
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName ?? string.Empty))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber ?? string.Empty))
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
                .ForMember(dest => dest.LastSeen, opt => opt.MapFrom(_ => DateTime.UtcNow))
                .ForMember(dest => dest.IsOnline, opt => opt.MapFrom(_ => false))
                .ForMember(dest => dest.IsPhoneVerified, opt => opt.MapFrom(_ => false))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(_ => true))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(_ => "Hey there! I'm using ShadowCat"))
                .ForMember(dest => dest.RefreshToken, opt => opt.Ignore())
                .ForMember(dest => dest.RefreshTokenExpiryTime, opt => opt.Ignore())
                .ForMember(dest => dest.IdentityKeyPublic, opt => opt.Ignore())
                .ForMember(dest => dest.SignedPreKeyPublic, opt => opt.Ignore())
                .ForMember(dest => dest.SignedPreKeySignature, opt => opt.Ignore())
                .ForMember(dest => dest.SignedPreKeyId, opt => opt.Ignore())
                .ForMember(dest => dest.PreKeyBundles, opt => opt.Ignore())
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(_ => string.Empty));
        }
    }
}