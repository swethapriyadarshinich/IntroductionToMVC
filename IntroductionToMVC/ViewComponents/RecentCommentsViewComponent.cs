using Microsoft.AspNetCore.Mvc;

namespace IntroductionToMVC.ViewComponents
{
    public class RecentCommentsViewComponent : ViewComponent
    {

        public async Task<IViewComponentResult> InvokeAsync(int totalComment)
        {
            // main method

            var commentsList = GetComments().Take(totalComment).ToList();


            return View(commentsList);
        }



        public List<string> GetComments()
        {

            return new List<string>()
            {
                "I am doing well.",
                "how are you ?",
                "Its raining outside"
            };
        }

    }
}
