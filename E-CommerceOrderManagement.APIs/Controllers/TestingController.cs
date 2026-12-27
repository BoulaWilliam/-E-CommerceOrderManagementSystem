
using Microsoft.AspNetCore.Mvc;

namespace E_CommerceOrderManagement.APIs.Controllers
{
    public class TestingController : BaseController
    {
        // Test 400 Bad Request
        [HttpGet("test-bad-request")]
        public IActionResult TestBadRequest()
        {
            throw new InvalidOperationException(
                "This is a test Bad Request exception.");
        }

        // Test 404 Not Found
        [HttpGet("test-not-found")]
        public IActionResult TestNotFound()
        {
            throw new KeyNotFoundException(
                "This is a test Not Found exception.");
        }

        // Test 403 Forbidden
        [HttpGet("test-forbidden")]
        public IActionResult TestForbidden()
        {
            throw new UnauthorizedAccessException(
                "This is a test Forbidden exception.");
        }

        // Test 500 Internal Server Error
        [HttpGet("test-server-error")]
        public IActionResult TestServerError()
        {
            throw new Exception(
                "This is a test Internal Server Error.");
        }
    }
}
