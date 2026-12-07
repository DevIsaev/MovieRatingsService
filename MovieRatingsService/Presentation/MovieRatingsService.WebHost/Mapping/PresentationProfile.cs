using AutoMapper;
using MovieRatingsService.Application.Models.Admin;
using MovieRatingsService.Application.Models.Movie;
using MovieRatingsService.Application.Models.Rating;
using MovieRatingsService.Application.Models.Review;
using MovieRatingsService.Application.Models.User;
using MovieRatingsService.WebHost.Requests.Admin;
using MovieRatingsService.WebHost.Requests.Movie;
using MovieRatingsService.WebHost.Requests.Rating;
using MovieRatingsService.WebHost.Requests.Review;
using MovieRatingsService.WebHost.Requests.User;
using MovieRatingsService.WebHost.Responses.Admin;
using MovieRatingsService.WebHost.Responses.Movie;
using MovieRatingsService.WebHost.Responses.Rating;
using MovieRatingsService.WebHost.Responses.Review;
using MovieRatingsService.WebHost.Responses.User;

namespace MovieRatingsService.WebHost.Mapping
{
    public class PresentationProfile : Profile
    {
        public PresentationProfile()
        {
            // Пользователи
            CreateMap<UserModel, UserResponse>();
            CreateMap<CreateUserRequest, CreateUserModel>();

            // Администраторы
            CreateMap<AdminModel, AdminResponse>();
            CreateMap<CreateAdminRequest, CreateAdminModel>();

            // Фильмы (UpdateMovieRequest -> UpdateMovieModel собирается в контроллере: Id приходит из адреса)
            CreateMap<MovieModel, MovieResponse>();
            CreateMap<CreateMovieRequest, CreateMovieModel>();

            // Оценки
            CreateMap<RatingModel, RatingResponse>();
            CreateMap<CreateRatingRequest, CreateRatingModel>();
            CreateMap<UpdateRatingRequest, UpdateRatingModel>();

            // Рецензии
            CreateMap<ReviewModel, ReviewResponse>();
            CreateMap<CreateReviewRequest, CreateReviewModel>();
            CreateMap<UpdateReviewRequest, UpdateReviewModel>();
        }
    }
}
