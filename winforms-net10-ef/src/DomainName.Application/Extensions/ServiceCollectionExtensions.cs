using System.Diagnostics.CodeAnalysis;

using BB84.Eventing;

using DomainName.Application.Abstractions.Application.Services;
using DomainName.Application.Services;
using DomainName.Application.ViewModels;

using Microsoft.Extensions.DependencyInjection;

namespace DomainName.Application.Extensions;

/// <summary>
/// The application service collection extensions class.
/// </summary>
[SuppressMessage("Style", "IDE0058", Justification = "Not relevant here, dependency injection.")]
internal static class ServiceCollectionExtensions
{
	/// <summary>
	/// Registers the required application services to the service collection.
	/// </summary>
	/// <param name="services">The service collection to enrich.</param>
	/// <returns>The enriched service collection.</returns>
	internal static IServiceCollection RegisterServices(this IServiceCollection services)
	{
		services.AddSingleton<IEventService, EventService>();
		services.AddSingleton<IProviderService, ProviderService>();
		services.AddSingleton<ISettingsService, SettingsService>();

		return services;
	}

	/// <summary>
	/// Registers the required view models to the service collection.
	/// </summary>
	/// <param name="services">The service collection to enrich.</param>
	/// <returns>The enriched service collection.</returns>
	internal static IServiceCollection RegisterViewModels(this IServiceCollection services)
	{
		services.AddSingleton<AboutViewModel>();
		services.AddSingleton<SettingsViewModel>();
		services.AddSingleton<MainViewModel>();

		return services;
	}
}
