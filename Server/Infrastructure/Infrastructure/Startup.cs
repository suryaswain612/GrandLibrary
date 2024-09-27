namespace Infrastructure
{
    using System.Net;
    using System.Text;
    using System.Text.Json;
    using System.Net.Http.Headers;
    using System.Text.Json.Serialization;

    using Microsoft.AspNetCore.Identity;
    using Microsoft.IdentityModel.Tokens;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.AspNetCore.Authentication.JwtBearer;

    using MediatR;

    using StackExchange.Redis;

    using Persistence.Context;

    using Domain.Entities;

    using Models;

    using Infrastructure.Services.Book;
    using Infrastructure.Services.Token;
    using Infrastructure.Services.Cache;
    using Infrastructure.Services.Image;
    using Infrastructure.Services.Identity;

    using Application.Interfaces;

    public static class Startup
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services
                .AddCacheService(configuration)
                .AddServices()
                .AddConfigurations(configuration)
                .AddIdentity(configuration)
                .AddCustomAuthentiation(configuration);

            return services;
        }

        private static IServiceCollection AddServices(this IServiceCollection services)
        {
            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
            };

            services.AddSingleton(jsonOptions);

            services
                .AddTransient<IMediator, Mediator>()
                .AddTransient<IUserService, UserService>();

            services.AddHttpClient<IOpenLibraryService, OpenLibraryService>(client =>
            {
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(
                    new MediaTypeWithQualityHeaderValue("application/json"));
            })
            .ConfigurePrimaryHttpMessageHandler(() =>
            {
                return new HttpClientHandler
                {
                    AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
                };
            });

            services.AddHttpClient<IImageCacheService, ImageCacheService>();

            services
                .AddTransient<IUserInteractionService, UserInteractionService>()
                .AddTransient<IBookService, BookService>()
                .AddScoped<IImageCacheService, ImageCacheService>();

            return services;
        }

        private static IServiceCollection AddIdentity(this IServiceCollection services, IConfiguration configuration)
        {
            services
                .AddTransient<IIdentityService, IdentityService>()
                .AddTransient<IJwtService, JwtService>()
                .AddIdentity<User, UserRole>(options =>
                {
                    options.Password.RequiredLength = 6;
                    options.Password.RequireDigit = false;
                    options.Password.RequireLowercase = false;
                    options.Password.RequireNonAlphanumeric = false;
                    options.Password.RequireUppercase = false;
                })
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders()
                .AddTokenProvider("GrandLibrary", typeof(DataProtectorTokenProvider<User>));

            return services;
        }

        public static IServiceCollection AddCustomAuthentiation(this IServiceCollection services, IConfiguration configuration)
        {
            var key = configuration.GetSection(nameof(TokenSettings)).GetValue<string>(nameof(TokenSettings.Key))!;
            var audience = configuration.GetSection(nameof(TokenSettings)).GetValue<string>(nameof(TokenSettings.Audience))!;
            var issuer = configuration.GetSection(nameof(TokenSettings)).GetValue<string>(nameof(TokenSettings.Issuer))!;

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(o =>
            {
                o.RequireHttpsMetadata = false;
                o.SaveToken = false;
                o.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,
                    ValidIssuer = issuer,
                    ValidAudience = audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
                };
            });

            return services;
        }

        private static IServiceCollection AddConfigurations(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<TokenSettings>(configuration.GetSection(nameof(TokenSettings)));

            return services;
        }

        public static IServiceCollection AddCacheService(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("Redis");
            var instancePrefix = "GrandLibrary_";

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Redis connection string is missing in configuration.");
            }

            if (connectionString.StartsWith("default:"))
            {
                var parts = connectionString.Replace("default:", "").Split('@');
                if (parts.Length != 2) throw new InvalidOperationException("Invalid Upstash Redis connection string format.");

                connectionString = $"{parts[1]},password={parts[0]},ssl=True,abortConnect=False";
            }

            if (!Uri.TryCreate($"rediss://{connectionString.Split(',')[0]}", UriKind.Absolute, out var redisUri))
            {
                throw new InvalidOperationException("Invalid Redis connection string format.");
            }

            var redisOptions = ConfigurationOptions.Parse(connectionString, true);

            var host = redisUri.Host;
            var port = redisUri.Port > 0 ? redisUri.Port : 6379;
            var password = redisOptions.Password ?? redisUri.UserInfo;
            var sslEnabled = redisOptions.Ssl;

            var redisConfigString = $"{host}:{port},ssl={sslEnabled.ToString().ToLower()},abortConnect=False,password={password}";

            var options = new ConfigurationOptions
            {
                EndPoints = { $"{host}:{port}" },
                Ssl = sslEnabled,
                AbortOnConnectFail = false,
                ReconnectRetryPolicy = new ExponentialRetry(5000),
                ConnectTimeout = 5000,
                SyncTimeout = 5000,
                DefaultDatabase = 0,
                ResolveDns = true,
                KeepAlive = 60,
                Password = password
            };

            var multiplexer = ConnectionMultiplexer.Connect(options);
            services.AddSingleton<IConnectionMultiplexer>(multiplexer);

            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = redisConfigString;
                options.InstanceName = instancePrefix;
            });

            services
                .AddSingleton<IKeyGeneratorService>(_ => new KeyGeneratorService(instancePrefix))
                .AddTransient<IRedisCacheService, RedisCacheService>();

            return services;
        }
    }
}