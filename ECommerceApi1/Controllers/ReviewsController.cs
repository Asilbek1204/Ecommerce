using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApi.Logic.Service;
using WebApi.Shared.DTO;
using WebApi.Shared.Exceptions;

namespace ECommerceApi1.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController(ReviewService reviewService) : ControllerBase
    {
        [AllowAnonymous]
        [HttpGet("{productId}")]
        public async Task<IActionResult> GetReviews([FromRoute] int productId) 
        {
            var reviews = await reviewService.GetProductReviewsAsync(productId);
            return Ok(reviews);

        }
    
        [HttpPost]
        public async Task<IActionResult> CreateReview([FromBody] ReviewCreateDto reviewCreateDto)
        {
            var review = await reviewService.CreateReviewAsync(reviewCreateDto);
            return Ok(review);
        }
    
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateReview([FromRoute] int id, [FromBody] ReviewCreateDto reviewDto)
        {
            var updatedReview = await reviewService.UpdateReviewAsync(id, reviewDto);
            return Ok(updatedReview);
        }

       
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReview([FromRoute] int id)
        {
            await reviewService.DeleteReviewAsync(id);
            return NoContent();
        }
    }
}
