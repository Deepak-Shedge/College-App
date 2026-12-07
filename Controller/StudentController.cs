using System.Reflection.Metadata.Ecma335;
using CollegeApp.StudentModel;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace CollegeApp.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        [HttpGet]
        public IEnumerable<Student> GetsudentName()
        {
            return CollegeRepo.students;

        }

       [HttpGet("{id:int}")]
        public ActionResult<Student> GetStudent(int id)
        {
             var student = CollegeRepo.students.FirstOrDefault(s => s.Id == id);

            if (student == null)
                return NotFound();

            return Ok(student);
        }

        [HttpDelete]
        public  ActionResult<Student> DeleteStudentbyid(int id)
        {
            var delete = CollegeRepo.students.Where(i=>i.Id==id).FirstOrDefault();

            if(delete==null)
                return NotFound();
                

             CollegeRepo.students.Remove(delete);

             return Ok(delete);
        }

        [HttpPost]
        public ActionResult<Student> AddStudent(Student student)
        {
            var previousid = CollegeRepo.students.LastOrDefault();

            int newid = previousid == null ? 1 : previousid.Id+1;

            student.Id=newid;

            CollegeRepo.students.Add(student);

            return Ok(student);
            

        }
    
        [HttpPut]
        public ActionResult<Student> UpdateStudent(Student student)
        {
            var existingStudent = CollegeRepo.students.Where(i=>i.Id==student.Id).FirstOrDefault();

            if(existingStudent==null)
                return NotFound();
                
            existingStudent.Id = student.Id;
            existingStudent.Email= student.Email;
            existingStudent.Address = student.Address;

            return Ok(existingStudent);
        } 

        [HttpPatch]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult updateone(int id, JsonPatchDocument<Student>patchDocument)
        {
            if(patchDocument==null)
             BadRequest();

            var existingstudent= CollegeRepo.students.Where(i=>i.Id==id).FirstOrDefault();

            if(existingstudent==null)
                NotFound();

            var student1 = new Student
            {
                Id= existingstudent.Id,
                Name=existingstudent.Name,
                Email=existingstudent.Email
            };    

            patchDocument.ApplyTo(student1,ModelState);

            if(!ModelState.IsValid)
                return BadRequest();

      
            existingstudent.Name=student1.Name;
            existingstudent.Email=student1.Email;

            return NoContent();

            
        }
        
    }
}