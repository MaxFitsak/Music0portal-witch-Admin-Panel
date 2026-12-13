using Application.Interfaces;
using Application.Mapping;
using Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IHomeService, HomeService>();
        services.AddScoped<IMusicService, MusicService>();

        services.AddScoped<IUserAdminService, UserAdminService>();
        services.AddScoped<ITrackAdminService, TrackAdminService>();
        services.AddScoped<IGenreAdminService, GenreAdminService>();

        services.AddAutoMapper(cfg =>
        {
            cfg.AddProfile<MaksymMusicProfile>();
        });

        return services;
    }
}
