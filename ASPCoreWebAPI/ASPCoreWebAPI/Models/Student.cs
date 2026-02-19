using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ASPCoreWebAPI.Models;

public partial class Student
{
    [Key] // Tells EF this is the Primary Key
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Tells EF the DB handles this value
    public int Id { get; set; }

    public string? StudentName { get; set; }

    public string? StudentGender { get; set; }

    public int? Age { get; set; }

    public int? Standard { get; set; }

    public string? FatherName { get; set; }
}
