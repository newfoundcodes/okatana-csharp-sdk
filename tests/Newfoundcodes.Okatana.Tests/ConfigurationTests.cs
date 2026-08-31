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

using Newfoundcodes.Okatana.Exceptions;

namespace Newfoundcodes.Okatana.Tests;

public sealed class ConfigurationTests
{
    [Fact]
    public void RequiresExplicitBaseUrl()
    {
        Assert.Throws<OkatanaConfigurationException>(() => new OkatanaClient(new OkatanaClientOptions { BaseUrl = "", ApiKey = "oka_test.secret" }));
    }

    [Fact]
    public void RequiresApiKey()
    {
        Assert.Throws<OkatanaConfigurationException>(() => new OkatanaClient(new OkatanaClientOptions { BaseUrl = "https://okatana.example.test", ApiKey = "" }));
    }

    [Theory]
    [InlineData("https://okatana.example.test", "https://okatana.example.test/api/v1/")]
    [InlineData("https://okatana.example.test/api/v1", "https://okatana.example.test/api/v1/")]
    [InlineData("https://example.test/okatana", "https://example.test/okatana/api/v1/")]
    public void NormalizesApiBaseUrl(string input, string expected)
    {
        using var client = new OkatanaClient(new HttpClient(new TestHttpMessageHandler((_, _) => TestHttpMessageHandler.Json("{}"))),
            new OkatanaClientOptions { BaseUrl = input, ApiKey = "oka_test.secret" });
        Assert.Equal(expected, client.BaseApiUri.ToString());
    }

    [Fact]
    public void RejectsQueryInBaseUrl()
    {
        Assert.Throws<OkatanaConfigurationException>(() => new OkatanaClient(new OkatanaClientOptions { BaseUrl = "https://example.test/?x=1", ApiKey = "oka_test.secret" }));
    }

    [Fact]
    public void RejectsEmbeddedCredentialsInBaseUrl()
    {
        Assert.Throws<OkatanaConfigurationException>(() => new OkatanaClient(new OkatanaClientOptions { BaseUrl = "https://user:password@example.test", ApiKey = "oka_test.secret" }));
    }
}
