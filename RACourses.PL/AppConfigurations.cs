using Microsoft.AspNetCore.Identity.UI.Services;
using RACourses.BLL.Services.Classes;
using RACourses.BLL.Services.Interfaces;
using RACourses.DAL.Models;
using RACourses.DAL.Repositories.Classes;
using RACourses.DAL.Repositories.Interfaces;
using RACourses.DAL.Utils;
using RACourses.PL.Utils;


namespace RACourses.PL
{
    public static class AppConfigurations
    {
        public static void AddConfig(this IServiceCollection services)
        {
            services.AddScoped<IEmailSender, EmailSetting>();
            services.AddScoped<ISeedData, SeedData>();
            

            services.AddScoped<ICategoryRepository,CategoryRepository>();
            services.AddScoped<ICourseRepository,CourseRepository>();
            services.AddScoped<ILessonRepository,LessonRepository>();
            services.AddScoped<IEnrollmentRepository,EnrollmentRepository>();
            services.AddScoped<IStudentLessonProgressRepository,StudentLessonProgressRepository>();
            services.AddScoped<ICertificateRepository,CertificateRepository>();
            services.AddScoped<IReviewRepository, ReviewRepository>();
            services.AddScoped<IUserRepository,UserRepository>();

            services.AddScoped<ICategoryService,CategoryService>();
            services.AddScoped<ICourseService,CourseService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IFileService, FileService>();
            services.AddScoped<ILessonService,LessonSerice>();
            services.AddScoped<ICheckoutService,CheckoutService>();
            services.AddScoped<ICertificateService,CertificateService>();
            services.AddScoped<IReviewService, ReviewService>();
            services.AddScoped<IUserService,UserService>();
            services.AddScoped<IAdminService,AdminService>();

        }
    }
}
