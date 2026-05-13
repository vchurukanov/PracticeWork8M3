using PracticeWork8.Models;

namespace PracticeWork8.ViewModels;

public class StatusOption
{
    public string Name { get; set; } = string.Empty;

    public RentalStatus Status { get; set; }
}