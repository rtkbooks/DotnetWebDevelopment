# HTTP and State Management

## HTTP is a stateless protocol

![image](images/http_is_stateless.png)

The **HTTP protocol** is a stateless one. This means that every HTTP request the server receives is independent and does not relate to requests that came prior to it. For example, imagine the following scenario: a request is made for the first ten user records, then another request is made for the next ten records.


## HTTP Request and Response Headers

![image](images/http_headers.png)

**HTTP headers** are name–value pairs that carry information about an HTTP request or response. The browser sends request headers such as `Host` to identify the destination, `Accept` to say which content types it can receive, `User-Agent` to describe the client, `Accept-Language` to indicate language preferences, and `Cookie` to send stored cookies. The server sends response headers such as `Content-Type` to describe the body’s format, `Content-Encoding` to indicate compression, `Cache-Control` to specify caching rules, and `Set-Cookie` to ask the browser to store or update a cookie. `Vary` tells caches which request headers can affect the response.

## HTTP Cookies

![image](images/cookies.png)

An **HTTP cookie** (also called **web cookie**, **Internet cookie**, **browser cookie**, or simply **cookie**) is a small block of data created by a web server while a user is browsing a website and placed on the user's computer or other device by the user's web browser. Cookies are placed on the device used to access a website, and more than one cookie may be placed on a user's device during a session.

Cookies serve useful and sometimes essential functions on the web. They enable web servers to store stateful information (such as items added in the shopping cart in an online store) on the user's device or to track the user's browsing activity (including clicking particular buttons, logging in, or recording which pages were visited in the past).They can also be used to save information that the user previously entered into form fields, such as names, addresses, passwords, and payment card numbers for subsequent use.

## Session Cookies vs Persistent Cookies

![image](images/session_cookies_and_persistent_cookies.png)

### What is a session cookie?

- A session cookie is a cookie set without an **Expires** or **Max-Age** attribute. The browser keeps it only for the current session and discards it when the session ends.
- Sites use session cookies to remember things during a single visit: that you're logged in, what's in your cart, or what you typed on step one of a form.

### What is a persistent cookie?
- A persistent cookie has an expiry date or a maximum age, so it survives browser restarts.
- Sites use persistent cookies to remember you between visits: keeping you signed in, saving your language, counting returning visitors, or showing ads based on past browsing.


## What is Session

![image](images/session.png)

A **web session** lets a website keep temporary information about a user across multiple HTTP requests. For example, when a user adds an item to their shopping cart and then goes to checkout, the website needs to find the same cart. In a typical server-side session, the server stores the cart data and sends the browser a **session ID** in a cookie. The browser sends that cookie with subsequent requests to the site, and the server uses the ID to look up the session data. A session can start before a user signs in and typically expires after a period of inactivity.

## What Is an Access Token?

![image](images/access_token.png)

An **access token** is a credential a client sends to access a protected resource. In this example, the browser receives an access token after sign-in. When it later requests protected data, it sends the token in the `Authorization: Bearer <token>` header. The server validates the token and grants access only if the request has the required permissions.