using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using lab_app.Validation;

namespace lab_app.Gravity.Models;


[ModelMetadataType(typeof(BookMetadata))]
public partial class Book
{
}

public class BookMetadata
{
    [Display(Name = "Tytuł")]
    [Required(ErrorMessage = "Tytuł jest wymagany")]
    [StringLength(400, MinimumLength = 2,
        ErrorMessage = "Tytuł musi mieć od 2 do 400 znaków")]
    public string? Title { get; set; }

    [Display(Name = "ISBN-13")]
    [Required(ErrorMessage = "ISBN jest wymagany")]
    [Isbn]
    public string? Isbn13 { get; set; }

    [Display(Name = "Język")]
    [Required(ErrorMessage = "Wybierz język")]
    public int? LanguageId { get; set; }

    [Display(Name = "Liczba stron")]
    [Range(1, 20000,
        ErrorMessage = "Liczba stron musi wynosić od 1 do 20000")]
    public int? NumPages { get; set; }

    [Display(Name = "Data wydania")]
    [DataType(DataType.Date)]
    public DateOnly? PublicationDate { get; set; }

    [Display(Name = "Wydawca")]
    public int? PublisherId { get; set; }

    [Display(Name = "Autorzy")]
    public virtual ICollection<Author> Authors { get; set; }
        = new List<Author>();
}


[ModelMetadataType(typeof(AuthorMetadata))]
public partial class Author
{
}

public class AuthorMetadata
{
    [Display(Name = "Autor")]
    [Required(ErrorMessage = "Podaj autora")]
    public string? AuthorName { get; set; }
}


[ModelMetadataType(typeof(PublisherMetadata))]
public partial class Publisher
{
}

public class PublisherMetadata
{
    [Display(Name = "Wydawca")]
    [Required(ErrorMessage = "Podaj nazwę wydawcy")]
    public string? PublisherName { get; set; }
}


[ModelMetadataType(typeof(BookLanguageMetadata))]
public partial class BookLanguage
{
}

public class BookLanguageMetadata
{
    [Display(Name = "Język")]
    [Required(ErrorMessage = "Podaj nazwę języka")]
    public string? LanguageName { get; set; }
}