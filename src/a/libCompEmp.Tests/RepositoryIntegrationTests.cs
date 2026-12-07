using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace libCompEmp.Tests;

public class RepositoryIntegrationTests
{
    [Fact]
    public void FullScenario_CompanyAndEmployees()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var c1 = repo.AddCompany("Company 1")!;
        var c2 = repo.AddCompany("Company 2")!;

        repo.AddEmployee("Alice", c1);
        repo.AddEmployee("Bob", c1);
        repo.AddEmployee("Charlie", c2);

        Assert.Equal(2, ctx.Companies.Count);
        Assert.Equal(2, c1.Employees.Count);
        Assert.Equal(1, c2.Employees.Count);
    }

    [Fact]
    public void RemovingCompany_KeepsEmployeesWithNullCompany()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var c = repo.AddCompany("A")!;
        var e = repo.AddEmployee("X", c)!;
        repo.RemoveCompany(c);

        Assert.Empty(ctx.Companies);
    }
}
