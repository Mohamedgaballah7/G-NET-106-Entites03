using System;
using System.Collections.Generic;
using System.Text;

namespace c_entities03.Entities
{
    public class Instructor
    {
        public int Id { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        public string? Bio { get; set; }

        public DateTime JoinedAt { get; set; }

        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
