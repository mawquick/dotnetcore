using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeeApp.Data;
using EmployeeApp.Models;

namespace EmployeeApp.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly VsmsDbContext _context;

        public EmployeesController(VsmsDbContext context)
        {
            _context = context;
        }

        // GET: Employees
        public async Task<IActionResult> Index(
            string searchQuery,
            int? deptFilter,
            string designationFilter,
            string statusFilter, // "active", "inactive", "all"
            string sortOrder,
            int pageNumber = 1,
            int pageSize = 10)
        {
            // Preserve filters in ViewData
            ViewData["CurrentSearch"] = searchQuery;
            ViewData["CurrentDept"] = deptFilter;
            ViewData["CurrentDesignation"] = designationFilter;
            ViewData["CurrentStatus"] = statusFilter ?? "active";
            ViewData["CurrentSort"] = sortOrder;
            ViewData["PageSize"] = pageSize;

            // Sort state toggles
            ViewData["NameSortParm"] = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["NoSortParm"] = sortOrder == "no" ? "no_desc" : "no";
            ViewData["DateSortParm"] = sortOrder == "date" ? "date_desc" : "date";

            var query = _context.Employees.AsQueryable();

            // 1. Search Query
            if (!string.IsNullOrEmpty(searchQuery))
            {
                searchQuery = searchQuery.Trim().ToLower();
                query = query.Where(e => 
                    (e.EmpName != null && e.EmpName.ToLower().Contains(searchQuery)) ||
                    (e.EmpNo != null && e.EmpNo.ToLower().Contains(searchQuery)) ||
                    (e.EmpEmail != null && e.EmpEmail.ToLower().Contains(searchQuery)) ||
                    (e.EmpNric != null && e.EmpNric.ToLower().Contains(searchQuery)) ||
                    (e.EmpDesignation != null && e.EmpDesignation.ToLower().Contains(searchQuery))
                );
            }

            // 2. Department Filter
            if (deptFilter.HasValue)
            {
                query = query.Where(e => e.DeptId == deptFilter.Value);
            }

            // 3. Designation Filter
            if (!string.IsNullOrEmpty(designationFilter))
            {
                query = query.Where(e => e.EmpDesignation == designationFilter);
            }

            // 4. Status Filter
            statusFilter = statusFilter?.ToLower() ?? "active";
            if (statusFilter == "active")
            {
                query = query.Where(e => e.IsActive == 1);
            }
            else if (statusFilter == "inactive")
            {
                query = query.Where(e => e.IsActive == 0);
            }

            // 5. Sorting
            query = sortOrder switch
            {
                "name_desc" => query.OrderByDescending(e => e.EmpName ?? ""),
                "no" => query.OrderBy(e => e.EmpNo),
                "no_desc" => query.OrderByDescending(e => e.EmpNo),
                "date" => query.OrderBy(e => e.HireDate),
                "date_desc" => query.OrderByDescending(e => e.HireDate),
                _ => query.OrderBy(e => e.EmpName ?? "") // Default sort by Name
            };

            // Get dynamic list of departments and designations for search filters
            ViewBag.Departments = await _context.Employees
                .Where(e => e.DeptId != null)
                .Select(e => e.DeptId)
                .Distinct()
                .OrderBy(d => d)
                .ToListAsync();

            ViewBag.Designations = await _context.Employees
                .Where(e => !string.IsNullOrEmpty(e.EmpDesignation))
                .Select(e => e.EmpDesignation)
                .Distinct()
                .OrderBy(d => d)
                .ToListAsync();

            // Header Statistics
            ViewBag.TotalCount = await _context.Employees.CountAsync();
            ViewBag.ActiveCount = await _context.Employees.CountAsync(e => e.IsActive == 1);
            ViewBag.InactiveCount = await _context.Employees.CountAsync(e => e.IsActive == 0);
            ViewBag.DeptCount = await _context.Employees.Where(e => e.DeptId != null).Select(e => e.DeptId).Distinct().CountAsync();

            // Paging
            int totalItems = await query.CountAsync();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            pageNumber = Math.Max(1, Math.Min(pageNumber, totalPages > 0 ? totalPages : 1));

            var employees = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewData["PageNumber"] = pageNumber;
            ViewData["TotalPages"] = totalPages;
            ViewData["TotalItems"] = totalItems;

            return View(employees);
        }

        // GET: Employees/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees
                .FirstOrDefaultAsync(m => m.EmpId == id);
            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        // GET: Employees/Create
        public IActionResult Create()
        {
            return View(new EmployeeMaster());
        }

        // POST: Employees/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EmpNo,Initial,EmpName,EmpNric,EmpBlk,EmpUnit,EmpAddr1,EmpAddr2,CitId,EmpPostcd,EmpState,EmpCountry,EmpHp,EmpEmail,EmpGender,EmpRace,EmpMarital,EmpDob,DeptId,EmpGrade,EmpDesignation,EmergContact1,EmergContact1Ph,EmergContact2,EmergContact2Ph,EmpType,AccessLevel,ReportTo,HireDate,LastWorkDate,EmpRmk,SalesLimit,CoyName,IsActive,IsSystemUser,SecondReportTo,ProbationEndDate,AppThresholdFrom,AppThresholdTo,LabourCategId,Nationality,PassTypeId")] EmployeeMaster employee)
        {
            // Server side uniqueness check for Employee Number
            if (await _context.Employees.AnyAsync(e => e.EmpNo == employee.EmpNo))
            {
                ModelState.AddModelError("EmpNo", "Employee Number already exists.");
            }

            if (ModelState.IsValid)
            {
                // Auto Audit properties
                employee.CreatedDate = DateTime.Now;
                employee.ModifiedDate = DateTime.Now;
                employee.CreatedUser = 1; // Default System Administrator
                employee.ModifiedUser = 1;

                _context.Add(employee);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Employee {employee.EmpName ?? employee.EmpNo} created successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(employee);
        }

        // GET: Employees/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }
            return View(employee);
        }

        // POST: Employees/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EmpId,EmpNo,Initial,EmpName,EmpNric,EmpBlk,EmpUnit,EmpAddr1,EmpAddr2,CitId,EmpPostcd,EmpState,EmpCountry,EmpHp,EmpEmail,EmpGender,EmpRace,EmpMarital,EmpDob,DeptId,EmpGrade,EmpDesignation,EmergContact1,EmergContact1Ph,EmergContact2,EmergContact2Ph,EmpType,AccessLevel,ReportTo,HireDate,LastWorkDate,EmpRmk,SalesLimit,CoyName,IsActive,IsSystemUser,SecondReportTo,ProbationEndDate,AppThresholdFrom,AppThresholdTo,LabourCategId,Nationality,PassTypeId")] EmployeeMaster employee)
        {
            if (id != employee.EmpId)
            {
                return NotFound();
            }

            // Server-side uniqueness check for Employee Number if it changed
            var original = await _context.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.EmpId == id);
            if (original != null && original.EmpNo != employee.EmpNo)
            {
                if (await _context.Employees.AnyAsync(e => e.EmpNo == employee.EmpNo))
                {
                    ModelState.AddModelError("EmpNo", "Employee Number already exists.");
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Audit changes
                    if (original != null)
                    {
                        employee.CreatedDate = original.CreatedDate;
                        employee.CreatedUser = original.CreatedUser;
                    }
                    employee.ModifiedDate = DateTime.Now;
                    employee.ModifiedUser = 1; // Default Admin

                    _context.Update(employee);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = $"Employee {employee.EmpName ?? employee.EmpNo} updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmployeeExists(employee.EmpId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(employee);
        }

        // POST: Employees/ToggleStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }

            employee.IsActive = (byte)(employee.IsActive == 1 ? 0 : 1);
            employee.ModifiedDate = DateTime.Now;
            employee.ModifiedUser = 1;

            _context.Update(employee);
            await _context.SaveChangesAsync();

            string status = employee.IsActive == 1 ? "Activated" : "Deactivated";
            TempData["SuccessMessage"] = $"Employee {employee.EmpName ?? employee.EmpNo} has been {status}!";
            return RedirectToAction(nameof(Index));
        }

        // POST: Employees/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Employee {employee.EmpName ?? employee.EmpNo} has been permanently deleted.";
            return RedirectToAction(nameof(Index));
        }

        private bool EmployeeExists(int id)
        {
            return _context.Employees.Any(e => e.EmpId == id);
        }
    }
}
