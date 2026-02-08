namespace DigikalaApiIngest.Data;

namespace DigikalaApiIngest.Data.Entities;

public sealed class ProductRow
{
    public long Id { get; set; }                 // local DB PK

    public long ProductId { get; set; }          // Digikala: products[].id

    public string UrlUri { get; set; } = null!;  // Digikala: products[].url.uri
    public string? TitleFa { get; set; }         // Digikala: products[].title_fa
    public string? TitleEn { get; set; }         // Digikala: products[].title_en

    // category (flattened)
    public long? CategoryId { get; set; }        // products[].category.id
    public string? CategoryTitleFa { get; set; } // products[].category.title_fa
    public string? CategoryCode { get; set; }    // products[].category.code

    // brand (flattened)
    public long? BrandId { get; set; }           // products[].brand.id
    public string? BrandTitleFa { get; set; }    // products[].brand.title_fa
    public string? BrandTitleEn { get; set; }    // products[].brand.title_en
    public string? BrandCode { get; set; }       // products[].brand.code
    public string? BrandLogoUrl { get; set; }    // products[].brand.logo.url[0]

    // images (only main image, flattened)
    public string? MainImageUrl { get; set; }    // products[].images.main.url[0]
    public string? MainImageWebpUrl { get; set; }// products[].images.main.webp_url[0]

    // rating (flattened)
    public double? RatingAverage { get; set; }   // products[].rating.rate
    public int? RatingCount { get; set; }        // products[].rating.count

    // stock/status (optional but useful)
    public string? Status { get; set; }          // products[].status
    public bool? IsOutOfStock { get; set; }      // derived from status == "out_of_stock"

    // ingest metadata
    public int Page { get; set; }
    public DateTime InsertedAtUtc { get; set; } = DateTime.UtcNow;
}
