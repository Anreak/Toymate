using Microsoft.AspNetCore.Razor.TagHelpers;

namespace ToyMate.Web.TagHelpers
{
    [HtmlTargetElement("money")]
    public class MoneyTagHelper : TagHelper
    {
        public decimal Value { get; set; }
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "span";
            var vi = System.Globalization.CultureInfo.GetCultureInfo("vi-VN");
            output.Content.SetHtmlContent(string.Format(vi, "{0:C0}", Value));
        }
    }
}
