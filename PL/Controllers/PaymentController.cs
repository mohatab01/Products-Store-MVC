

using BLL.Services.Abstraction;
using Microsoft.AspNetCore.Mvc;

using System.Security.Claims;
using Stripe.Checkout;
using Microsoft.AspNetCore.Http.Headers;
using PL.ActionResults;

namespace PL.Controllers
{
    public class PaymentController : Controller
    {
        
        private readonly ICardServices _cardServices;

        //public IActionResult Index()
        //{
        //    return View();
        //}
        public PaymentController(ICardServices cardServices)
        {
           _cardServices = cardServices;
        }
        public IActionResult Checkout(string id)
        {
            //Claim IdClaims = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            //var order = _cardServices.GetCartItems(IdClaims.Value.ToString());
            var order = new List<DamyProduct>
            {
                new DamyProduct
                {
                    Id=1,
                    Name="IPhone13",
                    CategoryId=1,
                    ImageUrl="1.jpg",
                    Price=900,
                    Description="This is Iphone13",
                    Quantity= 1
                },
                new DamyProduct
                {
                    Id=2,
                    Name="IPhone15",
                    CategoryId=1,
                    ImageUrl="1.jpg",
                    Price=1000,
                    Description="This is Iphone15",
                    Quantity=3
                }
            };
            
            var domain = "https://localhost:7216/";
            
            var options = new SessionCreateOptions
            {
                SuccessUrl = domain + $"Payment/OrderConfiermation",
                CancelUrl = domain + $"Account/Login",
                LineItems = new List<SessionLineItemOptions>(),
                Mode ="payment"
            };
            foreach (var item in order)
            {
                var sessionLineItem = new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        UnitAmount = (long)(item.Price * item.Quantity),
                        Currency = "USD",
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = item.Name
                        }
                    },
                    Quantity = item.Quantity
                };
                options.LineItems.Add(sessionLineItem);

            }
            var services = new SessionService();
            Session session = services.Create(options);
            Response.Headers.Add("Location", session.Url);
            return new StatusCodeResult(303);
        }
    }
}
