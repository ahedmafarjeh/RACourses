using Microsoft.AspNetCore.Http;
using RACourses.DAL.DTO.Requests;
using RACourses.DAL.DTO.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.BLL.Services.Interfaces
{
    public interface ICheckoutService
    {
        Task<CheckOutResponse> ProccessPaymentAsync(string courseId,string userId, HttpRequest Request);
        Task<bool> HandlePaymentSuccessAsync(string courseId, string userId);
        //Task<(bool Success, string Message)> HandleStripeWebhookAsync(string json, string signature);



    }
}
