using SomeCompany.Interview.EmployeeService.Application.UseCases.GetMonthlyReport;
using SomeCompany.Interview.EmployeeService.Application.UseCases.ReportHours;
using SomeCompany.Interview.EmployeeService.Domain.Models;
using SomeCompany.Interview.EmployeeService.Sdk;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace SomeCompany.Interview.EmployeeService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TimeReportsController : ControllerBase
    {
        private readonly ICompanyServiceAdapter _companyServiceAdapter;

        public TimeReportsController(ICompanyServiceAdapter companyServiceAdapter)
        {
            _companyServiceAdapter = companyServiceAdapter;
        }

        [HttpGet]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<ActionResult<EmployeeMonthlyReport[]>> GetReports([FromQuery] DateTime periodStart, [FromQuery] DateTime periodEnd)
        {
            var query = new GetMonthlyReportQuery
            {
                PeriodStart = periodStart,
                PeriodEnd = periodEnd
            };

            var result = _companyServiceAdapter.GetMonthlyReport(query);
            
            if (result.Any())
                return Ok(result);
            
            return NoContent();
        }

        [HttpPost]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<ActionResult> ReportTime([FromBody] ReportHoursCommand command)
        {
            _companyServiceAdapter.ReportHours(command);
            return NoContent();
        }
    }
}
