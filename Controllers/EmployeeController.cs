using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EmployeeDataManagement.Data;
using EmployeeDataManagement.Models;
using EmployeeDataManagement.ViewModels;
using EmployeeDataManagement.Utils;
using Microsoft.Data.Sqlite;

namespace EmployeeDataManagement
{
    public class EmployeeController : Controller
    {
        private readonly EmployeeDataManagementContext _context;
        private readonly IConfiguration _configuration;

        public EmployeeController(EmployeeDataManagementContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // GET: Employee
        [HttpGet]
        public async Task<IActionResult> Index(string searchNik, string searchName, int page = 1, int pageSize = 10)
        {
            // Pagination validation
            if (page < 1) page = 1;
            if (pageSize != 10 && pageSize != 20 && pageSize != 50) pageSize = 10;

            var query = _context.Employee.AsQueryable();

            if (!string.IsNullOrEmpty(searchName))
            {
                string namaTrim = searchName.Trim().ToLower();
                query = query.Where(e => e.FullName.ToLower().Contains(namaTrim));
            }

            if (!string.IsNullOrEmpty(searchNik))
            {
                string plainNik = searchNik.Trim();
                // Hashed the searchNik and match it
                string hashedInputNik = SecurityUtil.HashSHA256(plainNik);
                query = query.Where(e => e.HashedNIK == hashedInputNik);
            }

            int totalData = await query.CountAsync();

            int totalPages = (int)Math.Ceiling((double)totalData / pageSize);
            if (page > totalPages && totalPages > 0) page = totalPages;

            var employees = await query
                .OrderByDescending(e => e.CreateAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.SearchNik = searchNik;
            ViewBag.SearchName = searchName;

            ViewBag.CurrentPage = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalData = totalData;

            string nikKey = _configuration["CryptoSettings:NikKey"] ?? throw new InvalidOperationException("NIK Key missing");
            string nikIv = _configuration["CryptoSettings:NikIV"] ?? throw new InvalidOperationException("NIK IV missing");

            var indexViewModel = employees.Select(e =>
            {
                string plainNik = SecurityUtil.AESDecrypt(e.EncryptedNIK, nikKey, nikIv);

                string maskedNik = plainNik;
                if (plainNik.Length == 16)
                {
                    maskedNik = plainNik.Substring(0, 4) + new string('*', 10) + plainNik.Substring(14, 2);
                }

                return new EmployeeBaseViewModel
                {
                    Id = e.Id,
                    FullName = e.FullName,
                    Gender = e.Gender == "male" ? "Laki-laki" : "Perempuan",
                    BirthDate = e.BirthDate,
                    Address = e.Address,
                    Nationality = e.Nationality,
                    Nik = maskedNik
                };
            }).ToList();

            return View(indexViewModel);
        }


        // GET: Employee/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employee
                .FirstOrDefaultAsync(m => m.Id == id);
            if (employee == null)
            {
                return NotFound();
            }

            var rawNik = SecurityUtil.AESDecrypt(employee.EncryptedNIK, _configuration["CryptoSettings:NikKey"], _configuration["CryptoSettings:NikIV"]);

            var viewModel = new EmployeeFormViewModel
            {
                Id = employee.Id,
                RawNik = rawNik,
                FullName = employee.FullName,
                Gender = employee.Gender,
                BirthDate = employee.BirthDate,
                Address = employee.Address,
                Nationality = employee.Nationality
            };

            ViewBag.CountryList = NationListUtil.GetNationList();

            return View(viewModel);
        }

        // GET: Employee/Create
        [HttpGet]
        public IActionResult Create()
        {
            var countries = NationListUtil.GetNationList();
            ViewBag.CountryList = countries;
            return View();
        }

        // POST: Employee/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeeFormViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                string nikKey = _configuration["CryptoSettings:NikKey"] ?? throw new InvalidOperationException("NIK Key tidak ditemukan di Env!");
                string nikIv = _configuration["CryptoSettings:NikIV"] ?? throw new InvalidOperationException("NIK IV tidak ditemukan di Env!");

                var employee = new Employee
                {
                    Id = Guid.NewGuid(),
                    FullName = viewModel.FullName,
                    Gender = viewModel.Gender,
                    BirthDate = viewModel.BirthDate,
                    Address = viewModel.Address,
                    Nationality = viewModel.Nationality,

                    EncryptedNIK = SecurityUtil.AESEncrypt(viewModel.RawNik, nikKey, nikIv),
                    HashedNIK = SecurityUtil.HashSHA256(viewModel.RawNik),

                    CreateAt = DateTime.UtcNow,
                    UpdateAt = DateTime.UtcNow
                };

                try
                {
                    _context.Add(employee);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = $"Karyawan berhasil ditambahkan";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex) when (ex.InnerException is SqliteException sqliteEx && sqliteEx.SqliteErrorCode == 19)
                {
                    TempData["GlobalError"] = "Gagal menyimpan data! Nomor Induk Kependudukan (NIK) tersebut sudah terdaftar di sistem.";

                    ModelState.AddModelError("RawNik", "NIK sudah terdaftar!");
                }
                catch (Exception)
                {
                    TempData["GlobalError"] = "Terjadi kesalahan sistem internal saat memproses data.";
                }
            }

            ViewBag.CountryList = NationListUtil.GetNationList();
            return View(viewModel);
        }

        // GET: Employee/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employee.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }

            var rawNik = SecurityUtil.AESDecrypt(employee.EncryptedNIK, _configuration["CryptoSettings:NikKey"], _configuration["CryptoSettings:NikIV"]);

            var viewModel = new EmployeeFormViewModel
            {
                Id = employee.Id,
                RawNik = rawNik,
                FullName = employee.FullName,
                Gender = employee.Gender,
                BirthDate = employee.BirthDate,
                Address = employee.Address,
                Nationality = employee.Nationality
            };

            ViewBag.CountryList = NationListUtil.GetNationList();

            return View(viewModel);
        }

        // POST: Employee/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, EmployeeFormViewModel employee)
        {
            if (id != employee.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var oldEmployee = await _context.Employee.FindAsync(id);
                    if (oldEmployee == null)
                    {
                        return NotFound();
                    }

                    oldEmployee.FullName = employee.FullName;
                    oldEmployee.Gender = employee.Gender;
                    oldEmployee.BirthDate = employee.BirthDate;
                    oldEmployee.Address = employee.Address;
                    oldEmployee.Nationality = employee.Nationality;

                    _context.Update(oldEmployee);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = $"Data karyawan bernama {oldEmployee.FullName} berhasil diperbarui.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmployeeExists(employee.Id))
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

            ViewBag.CountryList = NationListUtil.GetNationList();
            return View(employee);
        }

        // POST: Employee/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var employee = await _context.Employee.FindAsync(id);

            if (employee == null)
            {
                TempData["Error"] = "Data karyawan tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            _context.Employee.Remove(employee);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Data karyawan berhasil dihapus";

            return RedirectToAction(nameof(Index));
        }

        private bool EmployeeExists(Guid id)
        {
            return _context.Employee.Any(e => e.Id == id);
        }
    }
}
