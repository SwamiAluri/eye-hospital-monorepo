using System;
using System.Threading.Tasks;
using Xunit;
using Consent.Function.Data;
using Consent.Function.Models;
using Microsoft.EntityFrameworkCore;

namespace Consent.Function.Tests
{
    public class ConsentDbIntegrationTests
    {
        [Fact]
        public async Task CanWriteAndReadConsentLedger_AllFields()
        {
            var options = new DbContextOptionsBuilder<ConsentDbContext>()
                .UseNpgsql("Host=localhost;Port=5432;Database=consent_test;Username=postgres;Password=postgres")
                .Options;
            using var db = new ConsentDbContext(options);
            var consent = new ConsentLedger
            {
                ConsentId = Guid.NewGuid(),
                PatientId = Guid.NewGuid(),
                EntityType = "record",
                EntityId = Guid.NewGuid(),
                DataElements = "[\"allergies\",\"medications\"]",
                PurposeOfUse = "treatment",
                Status = "granted",
                PolicyVersion = "v1.0",
                ActorId = Guid.NewGuid(),
                Provenance = "{\"ip\":\"127.0.0.1\"}",
                GrantedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddYears(1),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            db.Consents.Add(consent);
            await db.SaveChangesAsync();
            var loaded = await db.Consents.FindAsync(consent.ConsentId);
            Assert.NotNull(loaded);
            Assert.Equal(consent.PatientId, loaded.PatientId);
            Assert.Equal(consent.EntityType, loaded.EntityType);
            Assert.Equal(consent.Status, loaded.Status);
            Assert.Equal(consent.DataElements, loaded.DataElements);
            Assert.Equal(consent.Provenance, loaded.Provenance);
        }
    }
}
