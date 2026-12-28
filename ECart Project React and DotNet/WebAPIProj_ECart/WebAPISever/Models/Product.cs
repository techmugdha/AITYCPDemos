using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WebAPISever.Models;

public partial class Product
{
    [JsonPropertyName("ProductId")]
    public int ProductId { get; set; }


    [JsonPropertyName("ProductName")]
    public string ProductName { get; set; } = null!;
    
    [JsonPropertyName("Description")]
    public string Description { get; set; } = null!;

    [JsonPropertyName("Price")] 
    public decimal Price { get; set; }

    [JsonPropertyName("Deals")] 
    public string Deals { get; set; } = null!;

    [JsonPropertyName("IsInStock")] 
    public bool IsInStock { get; set; }

    [JsonPropertyName("CategoryId")]
    public int CategoryId { get; set; }

    [JsonPropertyName("ProductImage")]
    public string? ProductImage { get; set; }

    [JsonPropertyName("Category")]
    public virtual Category Category { get; set; } = null!;
}
