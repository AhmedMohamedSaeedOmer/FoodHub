using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace FoodHub.TagHelpers;


[HtmlTargetElement("a", Attributes = "fh-active")]
public class ActiveNavTagHelper : TagHelper
{
    [HtmlAttributeName("asp-controller")]
    public string? Controller { get; set; }

    [HtmlAttributeName("asp-area")]
    public string? Area { get; set; }

    [ViewContext]
    [HtmlAttributeNotBound]
    public ViewContext ViewContext { get; set; } = default!;

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.Attributes.RemoveAll("fh-active");      

        var values = ViewContext.RouteData.Values;
        var currentController = values["controller"]?.ToString();
        var currentArea = values["area"]?.ToString() ?? "";

        var sameController = string.Equals(Controller, currentController, StringComparison.OrdinalIgnoreCase);
        var sameArea = string.Equals(Area ?? "", currentArea, StringComparison.OrdinalIgnoreCase);

        if (sameController && sameArea)
        {
            var existing = output.Attributes["class"]?.Value?.ToString();
            output.Attributes.SetAttribute("class", $"{existing} active".Trim());
            output.Attributes.SetAttribute("aria-current", "page");
        }
    }
}
