# Middlewares in .NET

A **middleware** is a component that handles an HTTP request in ASP.NET Core. The components form a chain called the **request pipeline**. Common examples include logging a request, identifying the user, and checking whether the user has permission to access a resource.

## How a request moves through the pipeline

![Three middleware components with blue arrows for the request path and green arrows for the return path](images/middlewares.png)


## Clone the class project

[View the Middlewares project on GitHub](https://github.com/rtkbooks/Middlewares).

```bash
git clone https://github.com/rtkbooks/Middlewares.git
cd Middlewares
```
