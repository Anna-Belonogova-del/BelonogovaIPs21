namespace libCompEmp;

public class CEFactory : IDisposable
{
    private readonly Repository _repo;
    private bool _disposed;

    public CEFactory(Repository repository)
    {
        _repo = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public Company CreateCompany(string companyName)
    {
        if (_disposed) throw new ObjectDisposedException(nameof(CEFactory));
        var context = _repo.Context;
        int newId = context.Companies.Count == 0 ? 1 : context.Companies.Max(c => c.Id) + 1;
        var company = new Company(companyName, newId);
        context.Companies.Add(company);
        return company;
    }

    public Employee? CreateEmployee(string employeeName, int companyId)
    {
        if (_disposed) throw new ObjectDisposedException(nameof(CEFactory));
        var company = _repo.Context.Companies.FirstOrDefault(c => c.Id == companyId);
        if (company is null) return null;

        int newId = company.Employees.Count == 0 ? 1 : company.Employees.Max(e => e.Id) + 1;
        var employee = new Employee(employeeName, newId, company);
        company.Employees.Add(employee);
        return employee;
    }

    public Employee? CreateEmployee(string employeeName, Company company)
    {
        if (_disposed) throw new ObjectDisposedException(nameof(CEFactory));
        if (company is null) return null;
        return CreateEmployee(employeeName, company.Id);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}