using AutoMapper;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using WebApi.Data.Models;
using WebApi.Data.Repositories;
using WebApi.Logic.Interfaces;
using WebApi.Shared.DTO;
using WebApi.Shared.Exceptions;

namespace WebApi.Logic.Service;

public class ReviewService(
    ReviewRepository reviewRepository,
    IMapper mapper,
    IUserContext userContext)


{ 
    public async Task<List<ReviewReadDto>> GetProductReviewsAsync(int productId)
    {
        var reviews = await reviewRepository.GetProductReviewsAsync(productId)
          ?? throw new NotFoundException($"No reviews found for product with id: {productId}");
        var reviewDtos = mapper.Map<List<ReviewReadDto>>(reviews);
        return reviewDtos;
    }


    public async Task<ReviewReadDto> CreateReviewAsync(ReviewCreateDto reviewDto)
    {
        var review = mapper.Map<Review>(reviewDto);
        var userId = userContext.UserId;
        if (userId <= 0)
        {
            throw new BadRequestException("Invalid user ID.");
        }
        review.UserId = userId;
        var product = await reviewRepository.GetProductReviewByIdAsync(review.ProductId)
            ?? throw new BadRequestException($"Product NotFound with id: {review.ProductId}");
        await reviewRepository.CreateAsync(review);
        var reviewReadDto = mapper.Map<ReviewReadDto>(review);
        return reviewReadDto;
    }

    public async Task<ReviewReadDto> UpdateReviewAsync(int id, ReviewCreateDto reviewDto)
    {
        var review = await reviewRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Review not found with id: {id}");

        if (review.UserId != userContext.UserId) 
        {
            throw new UnauthorizedAccessException("You can only update your own reviews");
        }
        mapper.Map(reviewDto, review);
        await reviewRepository.UpdateAsync(review);
        var reviewReadDto = mapper.Map<ReviewReadDto>(review);
        return reviewReadDto;
    }

    public async Task DeleteReviewAsync(int id)
    {
        var review = await reviewRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Review not found with id: {id}");
        if (review.UserId != userContext.UserId) 
        {
            throw new UnauthorizedAccessException("You can only delete your own reviews");
        }


        await reviewRepository.DeleteAsync(review);
    }

}
