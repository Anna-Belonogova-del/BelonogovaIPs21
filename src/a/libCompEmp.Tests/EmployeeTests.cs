using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace libCompEmp.Tests;

public class EmployeeTests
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
    public void AddEmployee_WithoutFactory_ReturnsNull()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        var c = new Company("A", 1);
        ctx.Companies.Add(c);
        Assert.Null(repo.AddEmployee("John", c));
    }

    [Fact]
    public void AddEmployee_ByCompanyObject_Works()
    {
        var (_, repo, _) = CreateSut();
        var c = repo.AddCompany("A")!;
        var e = repo.AddEmployee("John", c);
        Assert.NotNull(e);
        Assert.Single(c.Employees);
    }

    [Fact]
    public void AddEmployee_ByCompanyId_Works()
    {
        var (_, repo, _) = CreateSut();
        var c = repo.AddCompany("A")!;
        var e = repo.AddEmployee("John", c.Id);
        Assert.NotNull(e);
    }

    [Fact]
    public void AddSeveralEmployees_IdsIncrementWithinCompany()
    {
        var (_, repo, _) = CreateSut();
        var c = repo.AddCompany("A")!;
        repo.AddEmployee("E1", c);
        repo.AddEmployee("E2", c);
        Assert.Equal(new[] { 1, 2 }, c.Employees.Select(e => e.Id));
    }

    [Fact]
    public void GetEmployees_ReturnsCompanyEmployees()
    {
        var (_, repo, _) = CreateSut();
        var c = repo.AddCompany("A")!;
        repo.AddEmployee("E1", c);
        repo.AddEmployee("E2", c);
        Assert.Equal(2, repo.GetEmployees(c).Count());
    }

    [Fact]
    public void GetEmployee_ByIds_Works()
    {
        var (_, repo, _) = CreateSut();
        var c = repo.AddCompany("A")!;
        var e = repo.AddEmployee("E1", c)!;
        var found = repo.GetEmployee(e.Id, c.Id);
        Assert.NotNull(found);
        Assert.Equal("E1", found!.Name);
    }

    [Fact]
    public void UpdateEmployee_ChangesName()
    {
        var (_, repo, _) = CreateSut();
        var c = repo.AddCompany("A")!;
        var e = repo.AddEmployee("Old", c)!;
        e.Name = "New";
        var updated = repo.UpdateEmployee(e, c);
        Assert.Equal("New", updated!.Name);
    }

    [Fact]
    public void RemoveEmployee_RemovesFromCompany()
    {
        var (_, repo, _) = CreateSut();
        var c = repo.AddCompany("A")!;
        var e = repo.AddEmployee("E1", c)!;
        repo.RemoveEmployee(e, c);
        Assert.Empty(c.Employees);
    }
}
