using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuranCenters.Api.Data;

namespace QuranCenters.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CentersController : ControllerBase
{
    private readonly AppDbContext _context;

    public CentersController(AppDbContext context)
    {
        _context = context;
    }

    // 1. قائمة المراكز مع إمكانية الفلترة حسب رمز الفرع: GET /api/centers?branchCode=BR-TRP-01
    [HttpGet]
    public async Task<IActionResult> GetCenters([FromQuery] string? branchCode)
    {
        var query = _context.QuranCenters.AsQueryable();

        if (!string.IsNullOrWhiteSpace(branchCode))
        {
            var code = branchCode.Trim();
            query = query.Where(c => c.BranchCode == code);
        }

        var centers = await query.ToListAsync();
        return Ok(centers);
    }

    // جلب الفروع: GET /api/centers/branches
    [HttpGet("branches")]
    public async Task<IActionResult> GetBranches()
    {
        var branches = await _context.Branches.ToListAsync();
        return Ok(branches);
    }

    // جلب الحلقات: GET /api/centers/circles
    [HttpGet("circles")]
    public async Task<IActionResult> GetCircles()
    {
        var circles = await _context.Circles.ToListAsync();
        return Ok(circles);
    }

    // 2. إضافة مركز جديد: POST /api/centers
    [HttpPost]
    public async Task<IActionResult> CreateCenter([FromBody] CreateCenterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.CenterCode) ||
            string.IsNullOrWhiteSpace(request.BranchCode) ||
            string.IsNullOrWhiteSpace(request.CenterName))
        {
            return UnprocessableEntity(new
            {
                message = "الحقول الأساسية (centerCode، branchCode، centerName) مطلوبة."
            });
        }

        var branchExists = await _context.Branches.AnyAsync(b => b.BranchCode == request.BranchCode.Trim());
        if (!branchExists)
        {
            return UnprocessableEntity(new { message = "الفرع المحدد (branchCode) غير موجود." });
        }

        var codeExists = await _context.QuranCenters.AnyAsync(c => c.CenterCode == request.CenterCode.Trim());
        if (codeExists)
        {
            return Conflict(new { message = "رمز المركز (centerCode) مستخدم مسبقاً." });
        }

        var center = new QuranCenter
        {
            CenterCode = request.CenterCode.Trim(),
            BranchCode = request.BranchCode.Trim(),
            CenterName = request.CenterName.Trim(),
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            AllowedRadiusMeters = request.AllowedRadiusMeters > 0 ? request.AllowedRadiusMeters : 100,
            IsActive = request.IsActive ?? true
        };

        _context.QuranCenters.Add(center);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCenters), new { branchCode = center.BranchCode }, center);
    }

    // 3. تعديل بيانات مركز: PUT /api/centers/{centerCode}
    [HttpPut("{centerCode}")]
    public async Task<IActionResult> UpdateCenter(string centerCode, [FromBody] UpdateCenterRequest request)
    {
        var center = await _context.QuranCenters.FirstOrDefaultAsync(c => c.CenterCode == centerCode);
        if (center == null)
        {
            return NotFound(new { message = "المركز المطلوب غير موجود." });
        }

        if (string.IsNullOrWhiteSpace(request.CenterName))
        {
            return UnprocessableEntity(new { message = "اسم المركز (centerName) لا يمكن أن يكون فارغاً." });
        }

        center.CenterName = request.CenterName.Trim();
        if (request.Latitude.HasValue) center.Latitude = request.Latitude;
        if (request.Longitude.HasValue) center.Longitude = request.Longitude;
        if (request.AllowedRadiusMeters.HasValue && request.AllowedRadiusMeters.Value > 0)
            center.AllowedRadiusMeters = request.AllowedRadiusMeters.Value;
        if (request.IsActive.HasValue) center.IsActive = request.IsActive.Value;

        await _context.SaveChangesAsync();
        return Ok(new { message = "تم تعديل بيانات المركز بنجاح.", center });
    }

    // 4. نقطة محمية لصلاحية Admin فقط: DELETE /api/centers/{centerCode}
    [Authorize(Roles = "Admin")]
    [HttpDelete("{centerCode}")]
    public async Task<IActionResult> DeleteCenter(string centerCode)
    {
        var center = await _context.QuranCenters.FirstOrDefaultAsync(c => c.CenterCode == centerCode);
        if (center == null)
        {
            return NotFound(new { message = "المركز المطلوب غير موجود." });
        }

        _context.QuranCenters.Remove(center);
        await _context.SaveChangesAsync();

        return Ok(new { message = "تم حذف المركز بنجاح.", deletedCenterCode = centerCode });
    }
}

public class CreateCenterRequest
{
    public string CenterCode { get; set; } = string.Empty;
    public string BranchCode { get; set; } = string.Empty;
    public string CenterName { get; set; } = string.Empty;
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public int AllowedRadiusMeters { get; set; } = 100;
    public bool? IsActive { get; set; } = true;
}

public class UpdateCenterRequest
{
    public string CenterName { get; set; } = string.Empty;
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public int? AllowedRadiusMeters { get; set; }
    public bool? IsActive { get; set; }
}