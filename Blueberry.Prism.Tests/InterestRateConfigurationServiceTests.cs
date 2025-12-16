using Blueberry.Prism.Api.Application.Services;
using Blueberry.Prism.Data.Entities;
using Blueberry.Prism.Data.Repositories;
using Moq;

namespace Blueberry.Prism.Tests
{
    [TestFixture]
    public class InterestRateConfigurationServiceTests
    {
        private Mock<IInterestRateConfigurationRepository> _repositoryMock;
        private InterestRateConfigurationService _service;

        [SetUp]
        public void SetUp()
        {
            _repositoryMock = new Mock<IInterestRateConfigurationRepository>(MockBehavior.Strict);
            _service = new InterestRateConfigurationService(_repositoryMock.Object);
        }

        [Test]
        public async Task GetById_ReturnsConfigWithConvertedDates()
        {
            var id = Guid.NewGuid();
            var config = new InterestRateConfiguration()
            {
                Id = id,
                SpreadGroup = "M_BB-TEST_NOT_REAL",
                AnnualInterestRate = 5.60m,
                EffectiveFrom = DateOnly.FromDateTime(DateTime.UtcNow),
                EffectiveUntil = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(10))
            };
            _repositoryMock.Setup(r => r.GetById(id)).ReturnsAsync(config);

            var result = await _service.GetById(id);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(config.Id));
            _repositoryMock.Verify(r => r.GetById(id), Times.Once);
        }

        [Test]
        public async Task GetById_ReturnsNull_WhenNotFound()
        {
            var id = Guid.NewGuid();
            _repositoryMock.Setup(r => r.GetById(id)).ReturnsAsync((InterestRateConfiguration)null);

            var result = await _service.GetById(id);

            Assert.That(result, Is.Null);
            _repositoryMock.Verify(r => r.GetById(id), Times.Once);
        }

        [Test]
        public async Task GetAllActive_ReturnsOnlyActiveConfigs()
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var configs = new List<InterestRateConfiguration>
            {
                new InterestRateConfiguration { Id = Guid.NewGuid(), SpreadGroup = "M_BB-USD-TEST", AnnualInterestRate = 3.40m, EffectiveFrom = today.AddDays(-10), EffectiveUntil = null },
                new InterestRateConfiguration { Id = Guid.NewGuid(), SpreadGroup = "M_BG-EUR-TEST", AnnualInterestRate = 2.30m, EffectiveFrom = today.AddDays(-20), EffectiveUntil = today.AddDays(-1) }
            };
            _repositoryMock.Setup(r => r.GetAll()).ReturnsAsync(configs);

            var result = (await _service.GetAllActive()).ToList();

            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0].SpreadGroup, Is.EqualTo("M_BB-USD-TEST"));
            _repositoryMock.Verify(r => r.GetAll(), Times.Once);
        }

        [Test]
        public async Task GetAll_ReturnsAllConfigsWithConvertedDates()
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var configs = new List<InterestRateConfiguration>
            {
                new InterestRateConfiguration { Id = Guid.NewGuid(), SpreadGroup = "M_BB-USD-TEST", AnnualInterestRate = 3.40m, EffectiveFrom = today, EffectiveUntil = null },
                new InterestRateConfiguration { Id = Guid.NewGuid(), SpreadGroup = "M_BG-EUR-TEST", AnnualInterestRate = 2.30m, EffectiveFrom = today, EffectiveUntil = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(10)) }
            };
            _repositoryMock.Setup(r => r.GetAll()).ReturnsAsync(configs);

            var result = (await _service.GetAll()).ToList();

            Assert.That(result.Count, Is.EqualTo(2));
            _repositoryMock.Verify(r => r.GetAll(), Times.Once);
        }

        [Test]
        public async Task GetBySpreadGroup_ReturnsFilteredConfigs()
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var configs = new List<InterestRateConfiguration>
            {
                new InterestRateConfiguration { Id = Guid.NewGuid(), SpreadGroup = "M_BB-USD-TEST", AnnualInterestRate = 3.40m, EffectiveFrom = today.AddDays(-10), EffectiveUntil = null },
                new InterestRateConfiguration { Id = Guid.NewGuid(), SpreadGroup = "M_BB-USD-TEST", AnnualInterestRate = 2.30m, EffectiveFrom = today.AddDays(-20), EffectiveUntil = today.AddDays(-1) }
            };
            _repositoryMock.Setup(r => r.GetBySpreadGroup("M_BB-USD-TEST")).ReturnsAsync(configs);

            var result = (await _service.GetBySpreadGroup("M_BB-USD-TEST")).ToList();

            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0].SpreadGroup, Is.EqualTo("M_BB-USD-TEST"));
            _repositoryMock.Verify(r => r.GetBySpreadGroup("M_BB-USD-TEST"), Times.Once);
        }

        [Test]
        public async Task GetBySpreadGroup_IncludeExpired_ReturnsAll()
        {
            var configs = new List<InterestRateConfiguration>
            {
                new InterestRateConfiguration { Id = Guid.NewGuid(), SpreadGroup = "M_BB-USD-TEST", AnnualInterestRate = 3.40m, EffectiveFrom = DateOnly.FromDateTime(DateTime.UtcNow), EffectiveUntil = null },
                new InterestRateConfiguration { Id = Guid.NewGuid(), SpreadGroup = "M_BB-USD-TEST", AnnualInterestRate = 2.30m, EffectiveFrom = DateOnly.FromDateTime(DateTime.UtcNow), EffectiveUntil = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)) }
            };
            _repositoryMock.Setup(r => r.GetBySpreadGroup("M_BB-USD-TEST")).ReturnsAsync(configs);

            var result = (await _service.GetBySpreadGroup("M_BB-USD-TEST", true)).ToList();

            Assert.That(result.Count, Is.EqualTo(2));
            _repositoryMock.Verify(r => r.GetBySpreadGroup("M_BB-USD-TEST"), Times.Once);
        }

        [Test]
        public void Create_Throws_WhenActiveConfigExists()
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var config = new InterestRateConfiguration { Id = Guid.NewGuid(), SpreadGroup = "M_BB-USD-TEST", AnnualInterestRate = 3.40m, EffectiveFrom = today, EffectiveUntil = null };
            var existing = new List<InterestRateConfiguration> { new InterestRateConfiguration { Id = Guid.NewGuid(), SpreadGroup = "M_BB-USD-TEST", AnnualInterestRate = 2.30m, EffectiveFrom = today.AddDays(-1), EffectiveUntil = null } };
            _repositoryMock.Setup(r => r.GetBySpreadGroup("M_BB-USD-TEST")).ReturnsAsync(existing);
            _repositoryMock.Setup(r => r.GetMaxEffectiveUntilForSpreadGroup("M_BB-USD-TEST")).ReturnsAsync((DateOnly?)null);

            var ex = Assert.ThrowsAsync<InvalidOperationException>(() => _service.Create(config));
            Assert.That(ex.Message, Does.Contain("already an active configuration"));
        }

        [Test]
        public void Create_Throws_WhenEffectiveFromNotAfterMaxEffectiveUntil()
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var config = new InterestRateConfiguration { Id = Guid.NewGuid(), SpreadGroup = "M_BB-USD-TEST", AnnualInterestRate = 3.40m, EffectiveFrom = today, EffectiveUntil = null };
            _repositoryMock.Setup(r => r.GetBySpreadGroup("M_BB-USD-TEST")).ReturnsAsync(new List<InterestRateConfiguration>());
            _repositoryMock.Setup(r => r.GetMaxEffectiveUntilForSpreadGroup("M_BB-USD-TEST")).ReturnsAsync(today);

            var ex = Assert.ThrowsAsync<InvalidOperationException>(() => _service.Create(config));
            Assert.That(ex.Message, Does.Contain("EffectiveFrom date must be greater"));
        }

        [Test]
        public async Task Create_Success()
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var config = new InterestRateConfiguration { Id = Guid.NewGuid(), SpreadGroup = "M_BB-USD-TEST", AnnualInterestRate = 3.40m, EffectiveFrom = today.AddDays(2), EffectiveUntil = null };
            _repositoryMock.Setup(r => r.GetBySpreadGroup("M_BB-USD-TEST")).ReturnsAsync(new List<InterestRateConfiguration>());
            _repositoryMock.Setup(r => r.GetMaxEffectiveUntilForSpreadGroup("M_BB-USD-TEST")).ReturnsAsync(today);
            _repositoryMock.Setup(r => r.Create(It.IsAny<InterestRateConfiguration>())).ReturnsAsync(config);

            var result = await _service.Create(config);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(config.Id));
            _repositoryMock.Verify(r => r.Create(It.IsAny<InterestRateConfiguration>()), Times.Once);
        }

        [Test]
        public void Update_Throws_WhenConfigNotFound()
        {
            var config = new InterestRateConfiguration { Id = Guid.NewGuid(), SpreadGroup = "M_BB-USD-TEST", AnnualInterestRate = 3.40m, EffectiveFrom = DateOnly.FromDateTime(DateTime.UtcNow), EffectiveUntil = null };
            _repositoryMock.Setup(r => r.GetById(config.Id)).ReturnsAsync((InterestRateConfiguration)null);

            var ex = Assert.ThrowsAsync<KeyNotFoundException>(() => _service.Update(config));
            Assert.That(ex.Message, Does.Contain("not found"));
        }

        [Test]
        public void Update_Throws_WhenActiveConfigExists()
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var config = new InterestRateConfiguration { Id = Guid.NewGuid(), SpreadGroup = "M_BB-USD-TEST", AnnualInterestRate = 3.40m, EffectiveFrom = today.AddDays(2), EffectiveUntil = null };
            var existing = new List<InterestRateConfiguration> { new InterestRateConfiguration { Id = Guid.NewGuid(), SpreadGroup = "M_BB-USD-TEST", AnnualInterestRate = 2.30m, EffectiveFrom = today.AddDays(-1), EffectiveUntil = null } };
            _repositoryMock.Setup(r => r.GetById(config.Id)).ReturnsAsync(new InterestRateConfiguration { Id = config.Id });
            _repositoryMock.Setup(r => r.GetBySpreadGroup("M_BB-USD-TEST")).ReturnsAsync(existing);
            _repositoryMock.Setup(r => r.GetMaxEffectiveUntilForSpreadGroup("M_BB-USD-TEST")).ReturnsAsync(today);

            var ex = Assert.ThrowsAsync<InvalidOperationException>(() => _service.Update(config));
            Assert.That(ex.Message, Does.Contain("already an active configuration"));
        }

        [Test]
        public void Update_Throws_WhenEffectiveFromNotAfterMaxEffectiveUntil()
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var config = new InterestRateConfiguration { Id = Guid.NewGuid(), SpreadGroup = "M_BB-USD-TEST", AnnualInterestRate = 3.40m, EffectiveFrom = today, EffectiveUntil = null };
            _repositoryMock.Setup(r => r.GetById(config.Id)).ReturnsAsync(new InterestRateConfiguration { Id = config.Id });
            _repositoryMock.Setup(r => r.GetBySpreadGroup("M_BB-USD-TEST")).ReturnsAsync(new List<InterestRateConfiguration>());
            _repositoryMock.Setup(r => r.GetMaxEffectiveUntilForSpreadGroup("M_BB-USD-TEST")).ReturnsAsync(today);

            var ex = Assert.ThrowsAsync<InvalidOperationException>(() => _service.Update(config));
            Assert.That(ex.Message, Does.Contain("EffectiveFrom date must be greater"));
        }

        [Test]
        public async Task Update_Success()
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var config = new InterestRateConfiguration { Id = Guid.NewGuid(), SpreadGroup = "M_BB-USD-TEST", AnnualInterestRate = 3.40m, EffectiveFrom = today.AddDays(2), EffectiveUntil = null };
            _repositoryMock.Setup(r => r.GetById(config.Id)).ReturnsAsync(new InterestRateConfiguration { Id = config.Id });
            _repositoryMock.Setup(r => r.GetBySpreadGroup("M_BB-USD-TEST")).ReturnsAsync(new List<InterestRateConfiguration>());
            _repositoryMock.Setup(r => r.GetMaxEffectiveUntilForSpreadGroup("M_BB-USD-TEST")).ReturnsAsync(today);
            _repositoryMock.Setup(r => r.Update(It.IsAny<InterestRateConfiguration>())).ReturnsAsync(config);

            var result = await _service.Update(config);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(config.Id));
            _repositoryMock.Verify(r => r.Update(It.IsAny<InterestRateConfiguration>()), Times.Once);
        }

        [Test]
        public async Task Delete_SetsEffectiveUntilToYesterday_IfConfigExists()
        {
            var id = Guid.NewGuid();
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var config = new InterestRateConfiguration { Id = id, SpreadGroup = "M_BB-USD-TEST", AnnualInterestRate = 3.40m, EffectiveFrom = today.AddDays(-10), EffectiveUntil = null };
            _repositoryMock.Setup(r => r.GetById(id)).ReturnsAsync(config);
            _repositoryMock.Setup(r => r.Update(It.IsAny<InterestRateConfiguration>())).ReturnsAsync(config);

            await _service.Delete(id);

            _repositoryMock.Verify(r => r.GetById(id), Times.Once);
            _repositoryMock.Verify(r => r.Update(It.Is<InterestRateConfiguration>(c => c.EffectiveUntil.HasValue)), Times.Once);
        }

        [Test]
        public async Task Delete_DoesNothing_IfConfigNotFound()
        {
            var id = Guid.NewGuid();
            _repositoryMock.Setup(r => r.GetById(id)).ReturnsAsync((InterestRateConfiguration)null);

            await _service.Delete(id);

            _repositoryMock.Verify(r => r.GetById(id), Times.Once);
            _repositoryMock.Verify(r => r.Update(It.IsAny<InterestRateConfiguration>()), Times.Never);
        }
    }
} 