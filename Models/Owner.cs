using System.Collections.Generic;

namespace PracticeWork8.Models;

public class Owner
{
    public int OwnerId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public List<RealEstateObject> RealEstateObjects { get; set; } = new();
}