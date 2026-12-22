using Hanishelf.Business.DTOs.Company;
using Hanishelf.Business.Services;
using Microsoft.AspNetCore.Mvc;

namespace Hanishelf.API.Controllers

{
    [ApiController]
    [Route("api/[controller]")]
    public class CompanyController : ControllerBase
    {

    private readonly CompanyService _companyService;
    public CompanyController(CompanyService companyService)
    {
        _companyService = companyService;
    }
    
    [HttpPost("register")]
    public async Task<IActionResult> Register(CompanyRegisterDto dto)
    {
        var result = await _companyService.RegisterCompanyAsync(dto);
        if(!result)
        {
            return BadRequest("Bu e-posta adresi zaten kayıtlı.");
        }

        return Ok("Şirket kaydı başarıyla oluşturuldu.");
    }

    }
}