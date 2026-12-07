namespace libCompEmp;

public class Repository : IRepository
{
    private CEFactory? _factory;

    public ApplicationContext Context { get; }

    public Repository(ApplicationContext context)
    {
        Context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public void FactoryRegistration(CEFactory factory)
    {
        _factory = factory;
    }

    public Company? AddCompany(string companyName)
    {
        if (_factory is null) return null;
        return _factory.CreateCompany(companyName);
    }

    public int AddCompanies(List<Company> companieslist)
    {
        if (_factory is null || companieslist is null) return 0;
        int count = 0;
        foreach (var c in companieslist)
        {
            if (c is null) continue;
            if (_factory.CreateCompany(c.Name) is not null) count++;
        }
        return count;
    }

    public Company? UpdateCompany(Company company)
    {
        if (company is null) return null;
        var existing = Context.Companies.FirstOrDefault(c => c.Id == company.Id);
        if (existing is null) return null;
        existing.Name = company.Name;
        return existing;
    }

    public void RemoveCompany(Company company)
    {
        if (company is not null) Context.Companies.Remove(company);
    }

    public IEnumerable<Company> GetCompanies() => Context.Companies;
    public Company? GetCompany(int id) => Context.Companies.FirstOrDefault(c => c.Id == id);

    public Employee? AddEmployee(string employeeName, Company company)
    {
        if (_factory is null || company is null) return null;
        return _factory.CreateEmployee(employeeName, company);
    }

    public Employee? AddEmployee(string employeeName, int companyId)
    {
        if (_factory is null) return null;
        return _factory.CreateEmployee(employeeName, companyId);
    }

    public int AddEmployees(List<Employee> emplist, Company company)
    {
        if (_factory is null || emplist is null || company is null) return 0;
        int count = 0;
        foreach (var e in emplist)
        {
            if (e is null) continue;
            if (_factory.CreateEmployee(e.Name, company) is not null) count++;
        }
        return count;
    }

    public Employee? UpdateEmployee(Employee employee, Company company)
    {
        if (employee is null || company is null) return null;
        var existing = company.Employees.FirstOrDefault(e => e.Id == employee.Id);
        if (existing is null) return null;
        existing.Name = employee.Name;
        return existing;
    }

    public void RemoveEmployee(Employee employee, Company company)
    {
        if (employee is null || company is null) return;
        company.Employees.Remove(employee);
    }

    public IEnumerable<Employee> GetEmployees(Company company)
    {
        if (company is null) return Enumerable.Empty<Employee>();
        return company.Employees;
    }

    public Employee? GetEmployee(int employeeId, int companyId)
    {
        var company = GetCompany(companyId);
        if (company is null) return null;
        return company.Employees.FirstOrDefault(e => e.Id == employeeId);
    }
}