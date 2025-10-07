using Microsoft.AspNetCore.Razor.TagHelpers;
using System.Security.Claims;

namespace ToyMate.Web.TagHelpers
{
    [HtmlTargetElement(Attributes = "asp-role")]
    public class RoleTagHelper : TagHelper
    {
        public string AspRole { get; set; } = string.Empty;
        private readonly IHttpContextAccessor _ctx;
        public RoleTagHelper(IHttpContextAccessor ctx) => _ctx = ctx;

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            var user = _ctx.HttpContext?.User;
            var ok = user != null && AspRole
                        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .Any(r => user.IsInRole(r));
            if (!ok) output.SuppressOutput();
        }
    }
}
