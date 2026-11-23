using MyTest.Models;
using System;
using System.ComponentModel.DataAnnotations;

namespace MyTest.Models;

public class Review
{
    public int Id { get; set; }

    [Required(ErrorMessage = "field is required")]
    [StringLength(100)]
    [Display(Name = "review content")]
    public string Content { get; set; }

    [Required]
    [Range(1, 5, ErrorMessage = "grade must be between 1 and 5")]
    [Display(Name = "grade")]
    public int Score { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "visit date")]
    public DateTime VisitDate { get; set; }

    [Display(Name = "Is Recommended?")]
    public bool IsRecommended { get; set; }

    public int StudentId { get; set; }
    public Students? Student { get; set; }
}