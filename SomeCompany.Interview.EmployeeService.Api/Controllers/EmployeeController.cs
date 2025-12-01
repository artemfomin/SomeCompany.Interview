using SomeCompany.Interview.EmployeeService.Application.UseCases.AddEmployee;
using SomeCompany.Interview.EmployeeService.Application.UseCases.RemoveEmployee;
using SomeCompany.Interview.EmployeeService.Domain.Models;
using SomeCompany.Interview.EmployeeService.Sdk;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace SomeCompany.Interview.EmployeeService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly ICompanyServiceAdapter _companyServiceAdapter;

        public EmployeeController(ICompanyServiceAdapter companyServiceAdapter)
        {
            _companyServiceAdapter = companyServiceAdapter;
        }

        [HttpGet]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<ActionResult<Employee[]>> GetEmployees()
        {
            if (_companyServiceAdapter.Employees.Any())
                return Ok(_companyServiceAdapter.Employees);
            return NoContent();
        }

        [HttpPost]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> AddEmployee([FromBody] AddEmployeeCommand request)
        {
            _companyServiceAdapter.AddEmployee(request);
            return NoContent();
        }

        [HttpDelete]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> DeleteEmployee([FromBody] RemoveEmployeeCommand request)
        {
            _companyServiceAdapter.RemoveEmployee(request);
            return NoContent();
        }
    }
}
