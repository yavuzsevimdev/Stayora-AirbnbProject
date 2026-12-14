using Microsoft.AspNetCore.Mvc;

namespace MYAcademy_AirbnbProject.ViewComponents.AdminLayoutViewComponents
{
    public class _AdminLayoutNavbarComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var routeData = ViewComponentContext.ViewContext.RouteData;

            var controller = routeData.Values["controller"]?.ToString() ?? "";
            var action = routeData.Values["action"]?.ToString() ?? "";

            var breadcrumb = ResolveBreadcrumb(controller, action);


            if (string.IsNullOrWhiteSpace(ViewData["Breadcrumb"]?.ToString()))
            {
                ViewData["Breadcrumb"] = breadcrumb.PageKey;
            }

            if (string.IsNullOrWhiteSpace(ViewData["BreadcrumbSection"]?.ToString()))
            {
                ViewData["BreadcrumbSection"] = breadcrumb.SectionKey;
            }

            return View();
        }

        private static (string? SectionKey, string? PageKey) ResolveBreadcrumb(string controller, string action)
        {
            return (controller.ToLowerInvariant(), action.ToLowerInvariant()) switch
            {
                ("dashboard", "index") => ("AdminSidebarGeneral", "AdminSidebarDashboard"),

                ("reservation", "reservationlist") => ("AdminSidebarReservationManagement", "AdminSidebarReservationList"),

                ("reservation", "reservationcalendar") => ("AdminSidebarReservationManagement", "AdminSidebarReservationCalendar"),

                ("house", "houselist") => ("AdminSidebarAccommodationManagement", "AdminSidebarAccommodations"),

                ("house", "featured houselist") => ("AdminSidebarAccommodationManagement", "AdminSidebarFeaturedManagement"),

                ("district", "districtlist") => ("AdminSidebarAccommodationManagement", "AdminSidebarDistricts"),

                ("district", "districtreport") => ("AdminSidebarAccommodationManagement", "AdminSidebarRegionalPerformance"),

                ("amenity", "amenitylist") => ("AdminSidebarAccommodationManagement", "AdminSidebarAmenities"),

                ("appuser", "appuserlist") => ("AdminSidebarCustomerManagement", "AdminSidebarCustomers"),

                ("review", "reviewmanagement") => ("AdminSidebarCustomerManagement", "AdminSidebarReviewManagement"),

                _ => (null, null)
            };
        }
    }
}