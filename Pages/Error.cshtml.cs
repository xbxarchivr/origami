using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;

namespace RazorPageDemo.Pages;

public class ErrorModel : PageModel
{
    public int ErrorCode { get; set; }
    public string ErrorCodeDesc { get; set; }

    public void OnGet(int id)
    {
        ErrorCode = id;
        if (ErrorCode == 404){
        	ErrorCodeDesc = "Page "; // really jank ik, fix incoming
        }
        ErrorCodeDesc += ReasonPhrases.GetReasonPhrase(ErrorCode);
    }
}

