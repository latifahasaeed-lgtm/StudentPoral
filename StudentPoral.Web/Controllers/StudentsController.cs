using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentPoral.Web.Data;
using StudentPoral.Web.Models;
using StudentPoral.Web.Models.Entities;

namespace StudentPoral.Web.Controllers
{
    public class StudentsController : Controller
    {
        private readonly ApplicaionDbContext dbContext;

        public StudentsController(ApplicaionDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddStudentViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var student = new Student
            {
                Id = Guid.NewGuid(),
                Name = viewModel.Name,
                Email = viewModel.Email,
                phone = viewModel.phone,
                Subscribed = viewModel.Subscribed
            };

            await dbContext.Students.AddAsync(student);
            await dbContext.SaveChangesAsync();

            TempData["SuccessMessage"] = "Student added successfully.";

            return RedirectToAction("Add");
        }

        // Keep this overload if you still need it (different parameter type).
        public async Task<IActionResult> Add(Student student)
        {
            student.Id = Guid.NewGuid();

            await dbContext.Students.AddAsync(student);
            await dbContext.SaveChangesAsync();

            TempData["SuccessMessage"] = "Student added successfully.";

            return RedirectToAction("Add");
        }

        [HttpGet]
        public async Task<IActionResult> List()
        {
            var students = await dbContext.Students.ToListAsync();
            return View(students);

        }
        [HttpGet]

        public async Task < IActionResult > Edit(Guid id)
            {
          var student=  await dbContext.Students.FindAsync(id);

            return View(student);
            }
        [HttpPost]
        public async Task<IActionResult> Edit(Student viewModel){
            var student = await dbContext.Students.FindAsync(viewModel.Id);
            if(student is not null)
            {
                student.Name = viewModel.Name;
                student.Email = viewModel.Email;
                student.phone = viewModel.phone;
                student.Subscribed = viewModel.Subscribed;
                await dbContext.SaveChangesAsync();
            }
        return RedirectToAction("List","students");

        }

        [HttpPost]
        public async Task<IActionResult> Delete(Student viewModel)
        {
            var student = await dbContext.Students.AsNoTracking().

                FirstOrDefaultAsync(x => x.Id == viewModel.Id);
            if (student is not null)
            {
                dbContext.Students.Remove(viewModel);
                await dbContext.SaveChangesAsync();
            }
            return RedirectToAction("List", "students");
        }
    }
}
