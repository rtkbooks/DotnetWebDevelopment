# Authentication and Authorization Infrastructure

## Clone the Sample Project

Before starting this chapter, clone the [Security sample project](https://github.com/rtkbooks/Security) and open it in your IDE. You’ll use this project to follow the ASP.NET Core authentication and authorization examples.

```bash
git clone https://github.com/rtkbooks/Security.git
cd Security
```

## Authentication and Authorization Setup in ASP.NET Core

![image](images/asp_net_authentication_and_authorization_flow.png)

In `Program.cs`, `AddAuthentication()` registers the services that identify the caller and lets you configure authentication schemes such as cookies. `AddAuthorization()` registers the services that enforce access rules and lets you configure policies such as requiring an Admin role. Both `UseAuthentication()` and `UseAuthorization()` are called at startup to add middleware to the request pipeline. When a request reaches that middleware, authentication runs first and sets `HttpContext.User` if it identifies the caller. Authorization then checks the endpoint’s access rules and lets the request reach the endpoint if those rules are satisfied.

## Authentication Scheme in ASP.NET Core

![image](images/authentication_scheme.png)

An **Authentication Scheme** in ASP.NET Core is a named registration that associates an authentication handler with its configuration. It tells ASP.NET Core which handler to use when performing authentication operations such as authenticating a request, signing in, signing out, challenging an unauthenticated user, or forbidding access. For example, the `"Cookies"` scheme uses `CookieAuthenticationHandler` to authenticate users through cookies, while the `"Bearer"` scheme uses `JwtBearerHandler` to validate JWT tokens. An application can register multiple authentication schemes, even using the same handler with different configurations, and specify which scheme should be used for each endpoint or authorization policy. A default authentication scheme can also be configured so that ASP.NET Core knows which scheme to use when none is explicitly specified. In short, the scheme determines which authentication registration to use, the handler determines how authentication is performed, and the options determine how the handler is configured.