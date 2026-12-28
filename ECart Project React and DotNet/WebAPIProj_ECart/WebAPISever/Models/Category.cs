using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WebAPISever.Models;

public partial class Category
{
    [JsonPropertyName("CategoryId")]
    public int CategoryId { get; set; }

    [JsonPropertyName("CategoryImage")]
    public string? CategoryImage { get; set; }

    [JsonPropertyName("CategoryName")]
    public string? CategoryName { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
