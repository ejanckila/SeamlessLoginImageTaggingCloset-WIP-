using System.Collections.Generic;

namespace SeamlessClosetReal.Models;

public class ClothingItem
{
    public string ImagePath { get; set; } = string.Empty;
    public List<string> Tags { get; set; } = new();

    public string TagsString => string.Join(", ", Tags);
}
