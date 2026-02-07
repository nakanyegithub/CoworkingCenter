using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CoworkingCenter.Infrastructure.Data;
using CoworkingCenter.Domain.Entities;

namespace CoworkingCenter.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkspacesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public WorkspacesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Workspace>>> GetWorkspaces()
        {
            return await _context.Workspaces.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Workspace>> GetWorkspace(Guid id)
        {
            var workspace = await _context.Workspaces.FindAsync(id);

            if (workspace == null)
            {
                return NotFound();
            }

            return workspace;
        }

        [HttpPost]
        public async Task<ActionResult<Workspace>> PostWorkspace(Workspace workspace)
        {
            _context.Workspaces.Add(workspace);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetWorkspace", new { id = workspace.Id }, workspace);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutWorkspace(Guid id, Workspace workspace)
        {
            if (id != workspace.Id)
            {
                return BadRequest();
            }

            _context.Entry(workspace).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!WorkspaceExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWorkspace(Guid id)
        {
            var workspace = await _context.Workspaces.FindAsync(id);
            if (workspace == null)
            {
                return NotFound();
            }

            _context.Workspaces.Remove(workspace);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool WorkspaceExists(Guid id)
        {
            return _context.Workspaces.Any(e => e.Id == id);
        }
    }
}