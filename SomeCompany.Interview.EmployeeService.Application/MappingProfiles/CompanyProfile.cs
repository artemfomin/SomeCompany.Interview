using AutoMapper;
using SomeCompany.Interview.EmployeeService.Application.UseCases.AddEmployee;
using SomeCompany.Interview.EmployeeService.Domain.Models;
using System.Diagnostics.CodeAnalysis;

namespace SomeCompany.Interview.EmployeeService.Application.MappingProfiles
{
    [ExcludeFromCodeCoverage]
    internal class CompanyProfile : Profile
    {
        public CompanyProfile()
        {
            CreateMap<AddEmployeeCommand, Employee>()
                .ForSourceMember(x => x.ContractStartDate, opt => opt.DoNotValidate())
                .ForMember(x => x.Id, opt => opt.Ignore());
        }
    }
}
