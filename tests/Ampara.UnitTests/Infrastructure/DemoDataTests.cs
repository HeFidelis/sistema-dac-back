using Ampara.Domain.Adoptions;
using Ampara.Domain.Enums;
using Ampara.Infrastructure.Persistence;
using static Ampara.UnitTests.TestData;

namespace Ampara.UnitTests.Infrastructure;

public class DemoDataTests
{
    private readonly DemoData.DemoSet _data = DemoData.Build("hash", Now);

    [Fact]
    public void Build_CreatesTheTeamAndTheAdopters()
    {
        Assert.Single(_data.Users, u => u.Role == UserRoleEnum.SuperAdmin);
        Assert.Equal(2, _data.Users.Count(u => u.Role == UserRoleEnum.Admin));
        Assert.Equal(8, _data.Users.Count(u => u.Role == UserRoleEnum.Adopter));
        Assert.Contains(_data.Users, u => u.Email == "admin@ampara.local");
        Assert.Contains(_data.Users, u => u.Email == "adotante@ampara.local");
        Assert.Equal(_data.Users.Count, _data.Users.Select(u => u.Email).Distinct().Count());
    }

    [Fact]
    public void Build_HasAnimalsInEveryStatus()
    {
        var animals = _data.Animals.Select(a => a.Animal).ToList();

        Assert.Equal(22, animals.Count);
        Assert.Equal(12, animals.Count(a => a.Status == AnimalStatusEnum.Available));
        Assert.Equal(3, animals.Count(a => a.Status == AnimalStatusEnum.InTreatment));
        Assert.Equal(7, animals.Count(a => a.Status == AnimalStatusEnum.Adopted));
    }

    [Fact]
    public void Build_HasRequestsInEveryStatus()
    {
        Assert.Equal(7, _data.Requests.Count(r => r.Status == AdoptionStatusEnum.Approved));
        Assert.Equal(4, _data.Requests.Count(r => r.Status == AdoptionStatusEnum.Rejected));
        Assert.Equal(7, _data.Requests.Count(r => r.Status == AdoptionStatusEnum.Pending));
        Assert.All(_data.Requests.Where(r => r.Status == AdoptionStatusEnum.Rejected), r => Assert.False(string.IsNullOrWhiteSpace(r.RejectionReason)));
    }

    [Fact]
    public void Build_EveryAdoptedAnimalHasExactlyOneApprovedRequest()
    {
        foreach (var animal in _data.Animals.Select(a => a.Animal).Where(a => a.Status == AnimalStatusEnum.Adopted))
            Assert.Single(_data.Requests, r => r.AnimalId == animal.Id && r.Status == AdoptionStatusEnum.Approved);
    }

    [Fact]
    public void Build_NoAdopterHasTwoOpenRequestsForTheSameAnimal()
    {
        var open = _data.Requests.Where(r => r.Status == AdoptionStatusEnum.Pending).ToList();

        Assert.Equal(open.Count, open.Select(r => (r.AdopterId, r.AnimalId)).Distinct().Count());
    }

    [Fact]
    public void Build_FillsEachOfTheLastSixMonthsOnTheDashboard()
    {
        var month = new DateOnly(Now.Year, Now.Month, 1);

        for (var i = 0; i < 6; i++, month = month.AddMonths(-1))
        {
            var current = month;
            Assert.Contains(_data.Animals, a => SameMonth(a.Animal.IntakeDate, current));
            Assert.Contains(_data.Requests, r => r.Status == AdoptionStatusEnum.Approved && SameMonth(DateOnly.FromDateTime(r.DecidedAt!.Value.UtcDateTime), current));
        }
    }

    [Fact]
    public void Build_KeepsEveryDateInThePast()
    {
        var today = DateOnly.FromDateTime(Now.UtcDateTime);

        Assert.All(_data.Animals, a => Assert.True(a.Animal.IntakeDate <= today));
        Assert.All(_data.Requests, r => Assert.True(r.CreatedAt <= Now && (r.DecidedAt is null || (r.DecidedAt >= r.CreatedAt && r.DecidedAt <= Now))));
    }

    [Fact]
    public void Build_GivesEveryAnimalItsOwnPhotoFile()
    {
        Assert.Equal(_data.Animals.Count, _data.Animals.Select(a => a.PhotoFile).Distinct().Count());
    }

    [Theory]
    [InlineData("Paçoca", "pacoca.jpg")]
    [InlineData("Fumaça", "fumaca.jpg")]
    [InlineData("Luna", "luna.jpg")]
    public void PhotoFileFor_RemovesAccentsAndLowercases(string name, string expected)
    {
        Assert.Equal(expected, DemoData.PhotoFileFor(name));
    }

    private static bool SameMonth(DateOnly date, DateOnly month) => date.Year == month.Year && date.Month == month.Month;
}
