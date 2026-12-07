using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace libCompEmp.Tests;

public class CompanyTests
{
    private (ApplicationContext, Repository, CEFactory) CreateSut()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        return (ctx, repo, factory);
    }

    [Fact]
    public void AddCompany_WithoutFactory_ReturnsNull()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        Assert.Null(repo.AddCompany("Test"));
    }

    [Fact]
    public void AddCompany_WithFactory_AddsCompany()
    {
        var (ctx, repo, _) = CreateSut();
        var company = repo.AddCompany("Test");
        Assert.NotNull(company);
        Assert.Single(ctx.Companies);
        Assert.Equal(1, company!.Id);
    }

    [Fact]
    public void AddSeveralCompanies_IdsIncrement()
    {
        var (ctx, repo, _) = CreateSut();
        repo.AddCompany("A");
        repo.AddCompany("B");
        repo.AddCompany("C");
        Assert.Equal(3, ctx.Companies.Count);
        Assert.Equal(new[] { 1, 2, 3 }, ctx.Companies.Select(c => c.Id));
    }

    [Fact]
    public void GetCompanies_ReturnsAll()
    {
        var (_, repo, _) = CreateSut();
        repo.AddCompany("A");
        repo.AddCompany("B");
        Assert.Equal(2, repo.GetCompanies().Count());
    }

    [Fact]
    public void GetCompany_ById_ReturnsCompany()
    {
        var (_, repo, _) = CreateSut();
        var c = repo.AddCompany("A");
        var found = repo.GetCompany(c!.Id);
        Assert.NotNull(found);
        Assert.Equal("A", found!.Name);
    }

    [Fact]
    public void GetCompany_InvalidId_ReturnsNull()
    {
        var (_, repo, _) = CreateSut();
        Assert.Null(repo.GetCompany(999));
    }

    [Fact]
    public void UpdateCompany_ChangesName()
    {
        var (_, repo, _) = CreateSut();
        var c = repo.AddCompany("Old");
        c!.Name = "New";
        var updated = repo.UpdateCompany(c);
        Assert.NotNull(updated);
        Assert.Equal("New", updated!.Name);
    }

    [Fact]
    public void RemoveCompany_RemovesFromContext()
    {
        var (ctx, repo, _) = CreateSut();
        var c = repo.AddCompany("A");
        repo.RemoveCompany(c!);
        Assert.Empty(ctx.Companies);
    }
}
