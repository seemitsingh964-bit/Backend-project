using Backend_project.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using System.Text.Json;

namespace Backend_project.Controllers
{
    [Route("api/[controller]/employeeId")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET api/employee/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var employee = await _context.EmployeeMaster.FindAsync(id);
            if (employee == null) return NotFound();
            return Ok(employee);
        }

        // POST api/employee
        [HttpPost]
        public async Task<IActionResult> CreateEmployee([FromBody] Employee employee)
        {
            if (employee == null) return BadRequest();

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEmployeeById), new { id = employee.Id }, employee);
        }

        // PUT api/employee/{id}  -- full update (replace)
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] Employee employee)
        {
            if (employee == null || id != employee.Id) return BadRequest();

            // Attach and mark modified
            _context.Entry(employee).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Employees.AnyAsync(e => e.Id == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        // PATCH api/employee/{id}  -- partial update by JSON object with properties to change
        // Example body: { "name": "Jane", "department": "R&D" }
        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchEmployee(int id, [FromBody] JsonElement patchDoc)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            if (patchDoc.ValueKind != JsonValueKind.Object) return BadRequest("Patch body must be a JSON object.");

            var employeeType = typeof(Employee);
            foreach (var prop in patchDoc.EnumerateObject())
            {
                var propName = prop.Name;
                if (string.Equals(propName, nameof(Employee.Id), StringComparison.OrdinalIgnoreCase))
                    continue; // do not allow Id modification

                var pi = employeeType.GetProperty(propName, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                if (pi == null || !pi.CanWrite) continue;

                object convertedValue = null;
                var targetType = Nullable.GetUnderlyingType(pi.PropertyType) ?? pi.PropertyType;

                try
                {
                    switch (prop.Value.ValueKind)
                    {
                        case JsonValueKind.String:
                            if (targetType == typeof(DateTime))
                                convertedValue = prop.Value.GetDateTime();
                            else
                                convertedValue = prop.Value.GetString();
                            break;
                        case JsonValueKind.Number:
                            if (targetType == typeof(int))
                                convertedValue = prop.Value.GetInt32();
                            else if (targetType == typeof(long))
                                convertedValue = prop.Value.GetInt64();
                            else if (targetType == typeof(float))
                                convertedValue = prop.Value.GetSingle();
                            else if (targetType == typeof(double))
                                convertedValue = prop.Value.GetDouble();
                            else if (targetType == typeof(decimal))
                                convertedValue = prop.Value.GetDecimal();
                            else
                                convertedValue = prop.Value.GetDouble();
                            break;
                        case JsonValueKind.True:
                        case JsonValueKind.False:
                            convertedValue = prop.Value.GetBoolean();
                            break;
                        case JsonValueKind.Null:
                            convertedValue = null;
                            break;
                        default:
                            // for arrays/objects, attempt to deserialize into the target type
                            convertedValue = JsonSerializer.Deserialize(prop.Value.GetRawText(), targetType);
                            break;
                    }
                }
                catch
                {
                    // ignore conversion errors for a single property; alternative: return BadRequest(...)
                    continue;
                }

                pi.SetValue(employee, convertedValue);
                // mark property as modified so EF will update only those columns
                _context.Entry(employee).Property(pi.Name).IsModified = true;
            }

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE api/employee/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
