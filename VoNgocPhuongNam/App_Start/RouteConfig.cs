using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace VoNgocPhuongNam
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
            name: "Trang chu",
            url: "",
            defaults: new { controller = "Sach", action = "Sach", id = UrlParameter.Optional }
            );

            routes.MapRoute(
                name: "Sach theo Chu De",
                url: "sach-theo-chu-de-{MaCD}",
                defaults: new { controller = "Sach", action = "SachTheoChuDe", MaCD = UrlParameter.Optional },
                namespaces: new string[] { "VoNgocPhuongNam.Controllers" }
            );

            routes.MapRoute(
                name: "Sach Theo NXB",
                url: "sach-theo-nxb-{MaNXB}",
                defaults: new { controller = "Sach", action = "SachTheoNXB", MaNXB = UrlParameter.Optional },
                namespaces: new string[] { "VoNgocPhuongNam.Controllers" }
            );

            routes.MapRoute(
                name: "Chi tiet sach",
                url: "chi-tiet-sach-{MaSach}",
                defaults: new { controller = "Sach", action = "ChiTietSach", MaSach = UrlParameter.Optional },
                namespaces: new string[] { "VoNgocPhuongNam.Controllers" }
            );

            routes.MapRoute(
                name: "Dang ky",
                url: "dang-ky",
                defaults: new { controller = "User", action = "DangKy" },
                namespaces: new string[] { "VoNgocPhuongNam.Controllers" }
            );

            routes.MapRoute(
                name: "Dang nhap",
                url: "dang-nhap",
                defaults: new { controller = "User", action = "DangNhap", id = UrlParameter.Optional },
                namespaces: new string[] { "VoNgocPhuongNam.Controllers" }
            );

            routes.MapRoute(
                name: "Trang tin",
                url: "trang-tin/{metatile}",
                defaults: new { controller = "Sach", action = "TrangTin", metatile = UrlParameter.Optional },
                namespaces: new string[] { "VoNgocPhuongNam.Controllers" }
            );


            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Sach", action = "Index", id = UrlParameter.Optional },
                namespaces: new[] { "VoNgocPhuongNam.Controllers" }
            );
        }


    }

}
