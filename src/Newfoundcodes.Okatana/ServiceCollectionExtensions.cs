/*
 * Okatana C# SDK - A Newfoundcodes project.
 *
 * Copyright (C) 2026 Jonathan Eldy Baldivicio
 *
 * Author: Jonathan Eldy Baldivicio
 * Contact: jonathaneldy.baldivicio@newfoundcodes.com
 *
 * SPDX-License-Identifier: AGPL-3.0-or-later
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU Affero General Public License as published
 * by the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 *
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
 * GNU Affero General Public License for more details.
 *
 * You should have received a copy of the GNU Affero General Public License
 * along with this program. If not, see <https://www.gnu.org/licenses/>.
 */

using Microsoft.Extensions.DependencyInjection;

namespace Newfoundcodes.Okatana;

public static class ServiceCollectionExtensions
{
    /// <summary>Registers <see cref="OkatanaClient"/> as a typed HttpClient.</summary>
    public static IHttpClientBuilder AddOkatanaClient(this IServiceCollection services, OkatanaClientOptions options)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(options);
        services.AddSingleton(options);

        return CreateBuilder(services);
    }

    /// <summary>Registers a typed Okatana client from a configuration factory.</summary>
    public static IHttpClientBuilder AddOkatanaClient(this IServiceCollection services, Func<IServiceProvider, OkatanaClientOptions> optionsFactory)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(optionsFactory);
        services.AddSingleton<OkatanaClientOptions>(optionsFactory);

        return CreateBuilder(services);
    }

    private static IHttpClientBuilder CreateBuilder(IServiceCollection services)
        => services.AddHttpClient<OkatanaClient>(client => client.Timeout = Timeout.InfiniteTimeSpan)
            .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
            {
                PooledConnectionLifetime = TimeSpan.FromMinutes(5),
                AllowAutoRedirect = false
            });
}
