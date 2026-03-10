using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using NetCoreSeguridadPersonalizada.Controllers;

namespace NetCoreSeguridadPersonalizada.Filters
{
    public class AuthorizeUsersAttribute :
        AuthorizeAttribute, IAuthorizationFilter
    {
        //ESTE METODO ES EL QUE PERMITIRA IMPEDIR EL ACCESO
        //A LOS ACTION/CONTROLLERS
        //EL FILTER SIMPLEMENTE SE ENCARGA DE INTERCEPTAR PETICIONES Y DECIDIR QUE HACER
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            //EL USUARIO QUE SE HA VALIDADO EN NUESTRA APP
            //ESTARÁ DENTRO DE Context Y EN UNA PROPIEDAD LLAMADA User
            //CUALQUIER USER ESTA COMPUESTO POR DOS CARACTERISTICAS:
            // 1)Identity: EL NOMBRE DEL USUARIO Y SI ES ACTIVO
            // 2)Principal: EL ROLE DEL USUARIO
            var user = context.HttpContext.User;
            //EL FILTRO SOLAMENTE PREGUNTARA SI EXISTE EL USER
            //Y SOLO ENTRA EN ACCION SI NO EXISTE
            if(user.Identity.IsAuthenticated == false)
            {
                //LO LLEVAMOS A LOGIN SI NO SE HA AUTENTIFICADO
                //A LA RUTA DEBEMOS ENVIARLE UN CONTROLLER Y UN ACTION
                //TAMBIEN PODRIAMOS ENVIARLE PARAMS...
                //controller=Home
                //action=Privacy
                //mensaje= Esto es un menssage
                RouteValueDictionary rutaLogin = new RouteValueDictionary(
                    new
                    {
                        controller="Managed",
                        action= "Login"
                    });
                //DEVOLVEMOS LA PETICION A LOGIN
                context.Result =
                    new RedirectToRouteResult(rutaLogin);
            }
        }
    }
}
