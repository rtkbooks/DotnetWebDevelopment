# Authentication vs. Authorization

![Authentication vs. Authorization](images/authentication_and_authorization.png)

**Authentication** verifies who you are, and **authorization** determines what you’re allowed to do. At school, showing your student ID helps staff verify your identity. On the school website, signing in serves the same purpose. In both cases, your identity can be verified while access to staff-only areas, such as the staff room or the staff page, is still denied.

## Authentication

![image](images/authentication.png)

**Authentication** is the process of verifying the identity of a user, service, or device before allowing access to protected resources.

> ***It answers the question:** Who are you?*

### Common Authentication Methods

- **Username and Password:** Verifies a user's identity by requiring a registered username or email address and a password. Access is granted when the provided credentials match the stored information.
- **Multi-Factor Authentication (MFA):** Adds an extra layer of security by requiring two or more different authentication factors, such as a password and a fingerprint or verification code.
- **Biometric Authentication:** Uses unique physical characteristics, such as fingerprints, facial recognition, or iris patterns, to verify a user's identity and provide secure access to a system.
- **One-Time Password (OTP):** Uses a temporary verification code sent through SMS, email, or an authenticator app. The code is valid for a limited time or a single use.
- **Single Sign-On (SSO):** Allows users to access multiple connected applications using a single set of login credentials. Users authenticate once through a central identity provider without logging in separately to each application.

## Authorization

![image](images/authorization.png)

**Authorization** determines which resources and operations an authenticated user or service is permitted to access.

> ***It answers the question:** What are you allowed to do?*

### Common Authorization Mechanisms

- **Role-Based Access Control (RBAC):** Assigns permissions based on predefined roles, such as administrator or employee.
- **Attribute-Based Access Control (ABAC):** Grants access based on attributes such as user identity, location, and time.
- **Access Control Lists (ACLs):** Specify which users or groups can access a resource and what actions they can perform.
- **Resource-Based Authorization:** Defines permissions directly on individual resources, such as files or API endpoints.
- **Policy-Based Authorization:** Uses predefined rules and conditions to determine whether access should be granted or denied.

## How Authentication and Authorization Work Together

![image](images/how_authentication_and_authorization_work_together.png)