namespace CollegeApp.StudentModel
{
    public static class CollegeRepo
    {
        public static List<Student> students {get;set;} = new List<Student>
            {
                new Student
                {
                    Id=1,
                    Name="Deepak",
                    Email="abc@mail.com",
                    Address="Pune"

                
                    
                },
            
                new Student
                    {
                        Id=2,
                        Name="Dinesh",
                        Email="asssbc@mail.com",
                        Address="ss"

                    
                        
                    }
            };
    }

    }
