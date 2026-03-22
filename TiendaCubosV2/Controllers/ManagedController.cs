//using Microsoft.AspNetCore.Authentication;
//using Microsoft.AspNetCore.Authentication.Cookies;
//using Microsoft.AspNetCore.Mvc;
////using NetCoreSeguridadEmpleados.Models;
////using NetCoreSeguridadEmpleados.Repositories;
//using System.Security.Claims;

//namespace NetCoreSeguridadEmpleados.Controllers
//{
//    public class ManagedController : Controller
//    {
        
//        public ManagedController()
//        {
            
//        }

//        public IActionResult Login()
//        {
//            return View();
//        }

//        [HttpPost]
//        public async Task<IActionResult> Login(string username, string password)
//        {
//            int idEmpleado = int.Parse(password);
//            //Empleado empleado = await this.repo.LogInEmpleadoAsync(username, idEmpleado);

//            //if (empleado != null)
//            {
                
//                ClaimsIdentity identity = new ClaimsIdentity(
//                    CookieAuthenticationDefaults.AuthenticationScheme,
//                    ClaimTypes.Name, ClaimTypes.Role);

//                
//                Claim claimName = new Claim(ClaimTypes.Name, username);
//                identity.AddClaim(claimName);

//                Claim claimId = new Claim(ClaimTypes.NameIdentifier, empleado.IdEmpleado.ToString());
//                identity.AddClaim(claimId);

//                ClaimsPrincipal userPrincipal = new ClaimsPrincipal(identity);

//                await HttpContext.SignInAsync(
//                    CookieAuthenticationDefaults.AuthenticationScheme,
//                    userPrincipal);

//                
//                string controller = TempData["controller"]?.ToString() ?? "Home";
//                string action = TempData["action"]?.ToString() ?? "Index";

//                if (TempData["id"] != null)
//                {
//                    string id = TempData["id"].ToString();
//                    return RedirectToAction(action, controller, new { id = id });
//                }
//                else
//                {
//                    return RedirectToAction(action, controller);
//                }
//            }
//            else
//            {
//                ViewData["MENSAJE"] = "Credenciales incorrectas";
//                return View();
//            }
//        }

//        public async Task<IActionResult> Logout()
//        {
//            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
//            return RedirectToAction("Index", "Home");
//        }

//        public IActionResult ErrorAcceso()
//        {
//            return View();
//        }
//    }
//}