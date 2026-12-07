using System.ComponentModel.DataAnnotations;
using CollegeApp.Controller;
using CollegeApp.Validator;

namespace CollegeApp.StudentModel
{
    
    public class Student
    {
        public int Id{get;set;}


        [Required(ErrorMessage ="Must name is required")]
        public string Name { get; set; } = string.Empty;

        [EmailAddress]

        public string Email { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        [DateAttribute]
        public DateTime addmisiondate{get;set;}


    }
}