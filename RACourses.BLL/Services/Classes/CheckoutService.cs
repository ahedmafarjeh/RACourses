
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using RACourses.BLL.Services.Interfaces;
using RACourses.DAL.DTO.Requests;
using RACourses.DAL.DTO.Responses;
using RACourses.DAL.Models;
using RACourses.DAL.Repositories.Interfaces;
using Stripe;
using Stripe.Checkout;
using Stripe.Climate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.BLL.Services.Classes
{
    public class CheckoutService : ICheckoutService
    {
        private readonly ICourseRepository courseRepository;
        private readonly IEnrollmentRepository enrollmentRepository;
        private readonly IEmailSender emailSender;
        private readonly UserManager<ApplicationUser> userManager;

        public CheckoutService(
            ICourseRepository courseRepository,
            IEnrollmentRepository enrollmentRepository,
            IEmailSender emailSender,
            UserManager<ApplicationUser> userManager)
        {
            this.courseRepository = courseRepository;
            this.enrollmentRepository = enrollmentRepository;
            this.emailSender = emailSender;
            this.userManager = userManager;
        }

        public async Task<CheckOutResponse> ProccessPaymentAsync(string courseId,string userId ,HttpRequest httpRequest)
        {
            var isEnrollmentFound = await enrollmentRepository.GetEnrollmentCourseAsync(courseId,userId);
            if (isEnrollmentFound != null)
            {
                throw new Exception("The student had already bought the course");
            }

            var course = await courseRepository.GetByIdAsync(courseId);
            if (course == null)
            {
                throw new Exception("Course not found");
            }
            Enrollment enrollment = new Enrollment
            {
                CourseId = courseId,
                StudentId = userId ,
                //Price = course.Price,
            };
            await enrollmentRepository.AddAsync(enrollment);
            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>
                {
                   new SessionLineItemOptions
                   {
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                        Currency = "USD",
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = course.Title,
                            Description = course.Description,
                        },
                        UnitAmount = (long)Math.Round(course.Price * 100, 0),
                        },
                        Quantity = 1,

                   }
                },
                Mode = "payment",
                SuccessUrl = $"{httpRequest.Scheme}://{httpRequest.Host}/api/Student/CheckOut/Success/{courseId}/{userId}",
                CancelUrl = $"{httpRequest.Scheme}://{httpRequest.Host}/checkout/cancel",
            };
           
            var service = new SessionService();
            var session = service.Create(options);
            enrollment.PaymentId = session.Id;
            await enrollmentRepository.UpdateAsync(enrollment);
            return new CheckOutResponse
            {
                Success = true,
                Message = "Payment session created successfully",
                PaymentId = session.Id,
                Url = session.Url
            };




        }


        public async Task<bool> HandlePaymentSuccessAsync(string courseId, string userId)
        {

            var enrollmentCourse = await enrollmentRepository.GetEnrollmentCourseAsync(courseId, userId);
            if (enrollmentCourse == null)
            {
                throw new Exception("This student is not enrolled in this course");
            }
            enrollmentCourse.IsPaid = true;
            await enrollmentRepository.UpdateAsync(enrollmentCourse);
            var subject = "Payment successful - RACourses";
            var body = $"<h1>Thank you for your payment </h1>"
                   + $"<p>your payment for course {enrollmentCourse.Course.Title}</p>"
                   + $"<p>Total Amount = {enrollmentCourse.Course.Price} $</p>";

            await emailSender.SendEmailAsync(enrollmentCourse.Student.Email, subject, body);
            return true;
        }

        //public async Task<(bool Success, string Message)> HandleStripeWebhookAsync(string json, string signature)
        //{
        //    const string webhookSecret = "whsec_45cbc8ac633ef96c2385a3890f19c214924737f547091bfb1e7a6c0fbc68758c";
        //    Event stripeEvent;

        //    try
        //    {
        //        stripeEvent = EventUtility.ConstructEvent(json, signature, webhookSecret);
        //    }
        //    catch (Exception ex)
        //    {
        //        return (false, $"Invalid signature: {ex.Message}");
        //    }
            
        //    if (stripeEvent.Type == "checkout.session.completed")
        //    {
        //        var session = stripeEvent.Data.Object as Session;
        //        var enrollment = await enrollmentRepository.GetByPaymentIdAsync(session.Id);

        //        if (enrollment == null)
        //            return (false, "Enrollment not found.");

        //        enrollment.IsPaid = true;
        //        await enrollmentRepository.UpdateAsync(enrollment);

        //        var subject = "Payment successful - RACourses";
        //        var body = $"<h1>Thank you for your payment </h1>" +
        //                   $"<p>Your payment for course {enrollment.Course.Title}</p>" +
        //                   $"<p>Total Amount = {enrollment.Course.Price}$</p>";

        //        await emailSender.SendEmailAsync(enrollment.Student.Email, subject, body);

        //        return (true, "Payment confirmed.");
        //    }

        //    return (true, "Unhandled event type.");
        //}

    }
}
