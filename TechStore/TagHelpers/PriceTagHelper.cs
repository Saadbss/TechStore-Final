using Microsoft.AspNetCore.Razor.TagHelpers;

namespace TechStore.TagHelpers
{
    [HtmlTargetElement("price")]
    public class PriceTagHelper : TagHelper
    {
        public decimal Value { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "span";
            output.Attributes.SetAttribute("class", "fw-bold text-success");
            output.Content.SetContent($"€ {Value:F2}");
        }
    }
}