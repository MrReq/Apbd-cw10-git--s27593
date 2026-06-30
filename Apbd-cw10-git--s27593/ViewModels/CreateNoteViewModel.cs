using System.ComponentModel.DataAnnotations;

namespace Apbd_cw10_git__s27593.ViewModels;

public class CreateNoteViewModel
{
    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;
}