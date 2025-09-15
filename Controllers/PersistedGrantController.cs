using OpenFinance_AuthTokenPersistenceApi.Data;
using OpenFinance_AuthTokenPersistenceApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace OpenFinance_AuthTokenPersistenceApi.Controllers
{
    [ApiController]
    [Route("persistedgrants")]
    public class PersistedGrantController : ControllerBase
    {
        private readonly OpenFinance_AuthTokenPersistenceApiContext _context;
        private readonly ILogger<PersistedGrantController> _logger;
        public PersistedGrantController(OpenFinance_AuthTokenPersistenceApiContext context, ILogger<PersistedGrantController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> StoreAsync([FromBody] PersistedGrant grant)
        {
            try
            {
                if (_context.PersistedGrants == null)
                {
                    _logger.LogInformation("Entity set OpenFinance_AuthTokenPersistenceApiContext.PersistedGrants is null");
                    return Problem("Entity set 'OpenFinance_AuthTokenPersistenceApiContext.PersistedGrants'  is null.");
                }

                _logger.LogInformation("Storing grant {GrantKey} for ClientId:{ClientId}, SubjectId:{SubjectId}",
                grant.Key, grant.ClientId, grant.SubjectId);

                await DeleteRefreshTokensExpiredAsync(grant.SubjectId ?? string.Empty);

                var existing = await _context.PersistedGrants.FindAsync(grant.Key);
                if (existing == null)
                {
                    _logger.LogInformation("Storing grant {GrantKey} adding newly.", grant.Key);
                    _context.PersistedGrants.Add(grant);
                }
                else
                {
                    _logger.LogInformation("Storing grant {GrantKey} is exists and going to update.", grant.Key);
                    _context.Entry(existing).CurrentValues.SetValues(grant);
                }
                await _context.SaveChangesAsync();

                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred StoreAsync");
                HandleException(ex);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        public async Task<ActionResult<PersistedGrant>> GetAsync([FromQuery] string key)
        {
            try
            {
                if (_context.PersistedGrants == null)
                {
                    return Problem("Entity set 'OpenFinance_AuthTokenPersistenceApiContext.PersistedGrants'  is null.");
                }
                var decodedKey = Uri.UnescapeDataString(key);
                _logger.LogInformation("Fetching grant with Key:{Key}", key);
                var grant = await _context.PersistedGrants.SingleOrDefaultAsync(r => r.Key == decodedKey);

                if (grant == null)
                {
                    _logger.LogWarning("No persisted grant found with key: {Key}", key);
                    return NotFound();
                }
                else
                {
                    _logger.LogInformation("Persisted grant retrieved for key: {Key}", key);
                    return Ok(grant);
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred GetAsync");
                HandleException(ex);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost("filter")]
        public async Task<ActionResult<IEnumerable<PersistedGrant>>> GetByFilterAsync([FromBody] GrantFilter filter)
        {
            try
            {
                if (_context.PersistedGrants == null)
                {
                    return Problem("Entity set 'OpenFinance_AuthTokenPersistenceApiContext.PersistedGrants'  is null.");
                }
                _logger.LogInformation("GetByFilterAsync Fetching grants with Filter: {@Filter}", filter);
                var query = _context.PersistedGrants.AsQueryable();

                if (!string.IsNullOrEmpty(filter.SubjectId))
                    query = query.Where(g => g.SubjectId == filter.SubjectId);

                if (!string.IsNullOrEmpty(filter.ClientId))
                    query = query.Where(g => g.ClientId == filter.ClientId);

                if (!string.IsNullOrEmpty(filter.SessionId))
                    query = query.Where(g => g.SessionId == filter.SessionId);

                return Ok(await query.ToListAsync());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred GetByFilterAsync");
                HandleException(ex);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete]
        public async Task<IActionResult> RemoveAsync([FromQuery] string key)
        {
            try
            {
                if (_context.PersistedGrants == null)
                {
                    return Problem("Entity set 'OpenFinance_AuthTokenPersistenceApiContext.PersistedGrants'  is null.");
                }
                var decodedKey = Uri.UnescapeDataString(key);
                _logger.LogInformation("Removing grant with Key:{Key}", key);
                var grant = await _context.PersistedGrants.SingleOrDefaultAsync(r => r.Key == decodedKey);
                if (grant == null) return NotFound();

                _context.PersistedGrants.Remove(grant);
                await _context.SaveChangesAsync();
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred RemoveAsync");
                HandleException(ex);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost("remove")]
        public async Task<IActionResult> RemoveManyAsync([FromBody] GrantFilter filter)
        {
            try
            {
                if (_context.PersistedGrants == null)
                {
                    return Problem("Entity set 'OpenFinance_AuthTokenPersistenceApiContext.PersistedGrants'  is null.");
                }
                _logger.LogInformation("Removing all grants matching Filter: {@Filter}", filter);
                var query = _context.PersistedGrants.AsQueryable();

                if (!string.IsNullOrEmpty(filter.SubjectId))
                    query = query.Where(g => g.SubjectId == filter.SubjectId);

                if (!string.IsNullOrEmpty(filter.ClientId))
                    query = query.Where(g => g.ClientId == filter.ClientId);

                if (!string.IsNullOrEmpty(filter.SessionId))
                    query = query.Where(g => g.SessionId == filter.SessionId);

                _context.PersistedGrants.RemoveRange(await query.ToListAsync());
                await _context.SaveChangesAsync();
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred RemoveManyAsync");
                HandleException(ex);
                return StatusCode(500, "Internal server error");
            }
        }
        private async Task DeleteRefreshTokensExpiredAsync(string subjectId)
        {
            try
            {
                if (_context.PersistedGrants == null)
                {
                    return;
                }
                var cutoffDate = DateTime.UtcNow.AddDays(-28);

                _logger.LogInformation("Deleting expired refresh tokens older than {CutoffDate} for SubjectId: {SubjectId}",
                    cutoffDate, subjectId);

                var tokensToDelete = await _context.PersistedGrants
                    .Where(x => x.Type == "refresh_token" && x.SubjectId == subjectId && x.Expiration < cutoffDate)
                    .ToListAsync();

                if (tokensToDelete.Any())
                {
                    _context.PersistedGrants.RemoveRange(tokensToDelete);
                    await _context.SaveChangesAsync();

                    _logger.LogInformation("Deleted {DeletedCount} expired refresh tokens for SubjectId: {SubjectId}",
                        tokensToDelete.Count, subjectId);
                }
                else
                {
                    _logger.LogInformation("No expired refresh tokens found to delete for SubjectId: {SubjectId}", subjectId);
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }
        private void HandleException(Exception ex)
        {
            _logger.LogError("Exception Message: {Message}", ex.Message);

            if (ex.InnerException != null)
            {
                _logger.LogError("InnerException Message: {InnerException}", ex.InnerException.Message);
            }

            _logger.LogError("Stack Trace: {StackTrace}", ex.StackTrace);
        }
    }
}
