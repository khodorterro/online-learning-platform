using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineLearning.BusinessLayer.Helpers;
using OnlineLearning.BusinessLayer.Interfaces;
using OnlineLearningPlatform.Presentation.DTOs;

namespace OnlineLearningPlatform.Presentation.Controllers
{
    [Route("api/Certificate")]
    [ApiController]
    public class CertificateController : ControllerBase
    {
        private readonly ICertificateService _service;
        private readonly IMapper _mapper;
        public CertificateController(ICertificateService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpPost("{courseId:int}")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Generate(int courseId)
        {
            int userId = User.GetUserId();
            var certificate = await _service.GenerateAsync(userId, courseId);
            return Ok(certificate);
        }

        [HttpGet("me")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetMyCertificates()
        {
            int userId = User.GetUserId();
            var certificates = await _service.GetUserCertificatesAsync(userId);

            return Ok(_mapper.Map<List<CertificateResponseDto>>(certificates));

        }
        [HttpGet("course/{courseId:int}")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetCertificateByCourseId([FromRoute] int courseId)
        {
            int userId = User.GetUserId();

            var certificate = await _service.GetByUserAndCourseAsync(userId, courseId);

            if (certificate == null)
                return NotFound("Certificate not found for this course.");

            return Ok(_mapper.Map<CertificateResponseDto>(certificate));
        }


    }
}
